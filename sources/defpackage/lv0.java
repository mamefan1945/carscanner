package defpackage;

import java.util.Collection;
import java.util.Iterator;
import java.util.Map;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class lv0 extends a0 {
    public final /* synthetic */ byte a;
    public final kv0 b;

    public /* synthetic */ lv0(kv0 kv0Var, byte b) {
        this.a = b;
        this.b = kv0Var;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean add(Object obj) {
        switch (this.a) {
            case 0:
                ((Map.Entry) obj).getClass();
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean addAll(Collection collection) {
        byte b = this.a;
        collection.getClass();
        switch (b) {
            case 0:
                throw new UnsupportedOperationException();
            default:
                throw new UnsupportedOperationException();
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final void clear() {
        byte b = this.a;
        kv0 kv0Var = this.b;
        switch (b) {
            case 0:
                kv0Var.clear();
                break;
            default:
                kv0Var.clear();
                break;
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean contains(Object obj) {
        byte b = this.a;
        kv0 kv0Var = this.b;
        switch (b) {
            case 0:
                if (!(obj instanceof Map.Entry)) {
                    return false;
                }
                Map.Entry entry = (Map.Entry) obj;
                int iG = kv0Var.g(entry.getKey());
                if (iG < 0) {
                    return false;
                }
                Object[] objArr = kv0Var.b;
                objArr.getClass();
                return im0.c(objArr[iG], entry.getValue());
            default:
                return kv0Var.containsKey(obj);
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public boolean containsAll(Collection collection) {
        switch (this.a) {
            case 0:
                collection.getClass();
                return this.b.e(collection);
            default:
                return super.containsAll(collection);
        }
    }

    @Override // defpackage.a0
    public final int d() {
        byte b = this.a;
        kv0 kv0Var = this.b;
        switch (b) {
            case 0:
                break;
        }
        return kv0Var.i;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean isEmpty() {
        byte b = this.a;
        kv0 kv0Var = this.b;
        switch (b) {
            case 0:
                break;
        }
        return kv0Var.isEmpty();
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.lang.Iterable, java.util.Set
    public final Iterator iterator() {
        byte b = this.a;
        kv0 kv0Var = this.b;
        switch (b) {
            case 0:
                return new iv0(kv0Var, (byte) 0);
            default:
                return new iv0(kv0Var, (byte) 1);
        }
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean remove(Object obj) {
        byte b = this.a;
        kv0 kv0Var = this.b;
        switch (b) {
            case 0:
                if (obj instanceof Map.Entry) {
                    Map.Entry entry = (Map.Entry) obj;
                    kv0Var.c();
                    int iG = kv0Var.g(entry.getKey());
                    if (iG >= 0) {
                        Object[] objArr = kv0Var.b;
                        objArr.getClass();
                        if (im0.c(objArr[iG], entry.getValue())) {
                            kv0Var.k(iG);
                            return true;
                        }
                    }
                }
                return false;
            default:
                kv0Var.c();
                int iG2 = kv0Var.g(obj);
                if (iG2 < 0) {
                    return false;
                }
                kv0Var.k(iG2);
                return true;
        }
    }

    @Override // java.util.AbstractSet, java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean removeAll(Collection collection) {
        byte b = this.a;
        kv0 kv0Var = this.b;
        collection.getClass();
        switch (b) {
            case 0:
                kv0Var.c();
                break;
            default:
                kv0Var.c();
                break;
        }
        return super.removeAll(collection);
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean retainAll(Collection collection) {
        byte b = this.a;
        kv0 kv0Var = this.b;
        collection.getClass();
        switch (b) {
            case 0:
                kv0Var.c();
                break;
            default:
                kv0Var.c();
                break;
        }
        return super.retainAll(collection);
    }
}
