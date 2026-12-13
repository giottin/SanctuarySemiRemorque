"""Client RCON de test strictement limité au serveur isolé de ce projet."""
from pathlib import Path
import socket
import struct
import sys
command = "/smtdiscoveryregression" if "--discovery" in sys.argv else ("/manage save" if "--save" in sys.argv else ("/smtverifysaved" if "--saved" in sys.argv else "/smtvalidate"))

ROOT=Path(__file__).resolve().parents[1]
if not (ROOT/'Build/IsolatedServer/SANCTUARY-ISOLATED-TEST.txt').exists(): raise SystemExit('Serveur isolé requis')
secret=(ROOT/'Build/native-rcon-secret.txt').read_text(encoding='utf-8-sig').strip()

def send(sock,ident,kind,payload):
    body=struct.pack('<ii',ident,kind)+payload.encode('utf8')+b'\0\0'
    sock.sendall(struct.pack('<i',len(body))+body)

def exact(sock,size):
    data=b''
    while len(data)<size:
        part=sock.recv(size-len(data))
        if not part: raise RuntimeError('Connexion locale fermée')
        data+=part
    return data

def read(sock):
    size=struct.unpack('<i',exact(sock,4))[0]
    if not 10<=size<=1000000: raise RuntimeError('Taille de paquet RCON invalide')
    data=exact(sock,size)
    ident,kind=struct.unpack('<ii',data[:8])
    return ident,kind,data[8:-2].decode('utf8',errors='replace')

with socket.create_connection(('127.0.0.1',3302),timeout=10) as sock:
    sock.settimeout(20)
    send(sock,1,3,secret)
    ident,_,_=read(sock)
    if ident==-1: raise RuntimeError('Authentification locale refusée')
    send(sock,2,2,command)
    for _ in range(3):
        ident,_,payload=read(sock)
        if ident==2:
            print(payload or 'Commande de validation interne transmise au serveur isolé.')
            break
