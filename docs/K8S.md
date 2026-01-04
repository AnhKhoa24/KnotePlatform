## Check list namespace:

```bash
kubectl get ns
kubectl delete namespace kafka
```

## Apply

```bash
kubectl apply -f kafka.yaml
```

## Xem tất cả resource trong namespace

```
kubectl get all -n kafka
```

## Chỉ xem Pod

```
kubectl get pods -n kafka
```
