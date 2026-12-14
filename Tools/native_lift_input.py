"""Bind lift locks using only the original client component schema."""
import copy

def install_lift_lock(ns):
    data, save, ptr = (ns[k] for k in ("data", "save", "ptr"))
    # Native locking disables the driving controller rather than Drivable, so
    # the engine/fuel status is preserved throughout the lift.
    vehicle = data(348)
    vehicle['States'].append('SanctuaryLiftLocked')
    for key, enabled in [('OnStateEnabledEvents', False)]:
        vehicle[key].append({'m_PersistentCalls': {'m_Calls': [{
            'm_Target': ptr(351), 'm_TargetAssemblyTypeName': 'UnityEngine.Behaviour, UnityEngine.CoreModule',
            'm_MethodName': 'set_enabled', 'm_Mode': 6,
            'm_Arguments': {'m_ObjectArgument': ptr(0), 'm_ObjectArgumentAssemblyTypeName': '',
                            'm_IntArgument': 0, 'm_FloatArgument': 0., 'm_StringArgument': '', 'm_BoolArgument': enabled},
            'm_CallState': 2,
        }]}})
    vehicle['OnStateChangedEvents'].append({'m_PersistentCalls': {'m_Calls': []}})
    vehicle['OnStateDisabledEvents'].append({'m_PersistentCalls': {'m_Calls': []}})
    vehicle['States'].append('SanctuaryLiftDriving')
    call = copy.deepcopy(vehicle['OnStateEnabledEvents'][-1])
    call['m_PersistentCalls']['m_Calls'][0]['m_Arguments']['m_BoolArgument'] = True
    vehicle['OnStateEnabledEvents'].append(call)
    vehicle['OnStateDisabledEvents'].append(copy.deepcopy(vehicle['OnStateEnabledEvents'][-2]))
    vehicle['OnStateChangedEvents'].append({'m_PersistentCalls': {'m_Calls': []}})
    save(348, vehicle)
