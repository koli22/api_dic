import requests
import sys

BASE_URL = "http://localhost:5261/kv"


class webReq:
    def put_value(self, key, payload_val):
        payload = {"value": str(payload_val)}

        put_response = requests.put(f"{BASE_URL}/{key}", json=payload, verify=False)
        print(f"PUT Status: {put_response.status_code}")

        return put_response

    def get_value(self, key):
        get_response = requests.get(f"{BASE_URL}/{key}", verify=False)
        if get_response.status_code == 200:
            data = get_response.json()
            print(f"GET Result: {data}")
        else:
            print(f"GET Failed: {get_response.status_code}")

        return get_response

    def delete_key(self, key):
        delete_response = requests.delete(f"{BASE_URL}/{key}", verify=False)
        print(f"DELETE Status: {delete_response.status_code}")

        return delete_response

    def get_all_with_prefix(self, prefix):
        _list = requests.get(f"{BASE_URL}?prefix={prefix}", verify=False)
        print(_list.json())

        return _list

    def delete(self):
        res = requests.delete(f"{BASE_URL}/clear`", verify=False)
        print(res)


r = webReq()
while True:
    i = str(input("> "))

    if (i == "exit"):
        break

    i = i.split(" ")
    print(i)

    if (i[0] == "put"):
        if (len(i) == 3):
            res = r.put_value(key=str(i[1]), payload_val=str(i[2]))
    elif (i[0] == "get"):
        if (len(i) == 2):
            res = r.get_value(key=str(i[1]))
    elif (i[0] == "delete"):
        if (len(i) == 2):
            res = r.delete_key(key=str(i[1]))
    elif (i[0] == "prefix"):
        if (len(i) == 2):
            res = r.get_all_with_prefix(prefix=str(i[1]))
        if (len(i) == 1):
            res = r.get_all_with_prefix(prefix=str(""))
    elif (i[0] == "clear"):
        print("clear")
        res = r.delete()