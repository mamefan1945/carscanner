package defpackage;

import java.io.Serializable;
import java.util.AbstractList;
import java.util.Arrays;
import java.util.Collection;
import java.util.ConcurrentModificationException;
import java.util.Iterator;
import java.util.List;
import java.util.ListIterator;
import java.util.RandomAccess;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class os0 extends z implements RandomAccess, Serializable {
    public Object[] a;
    public final int b;
    public int c;
    public final os0 d;
    public final ps0 e;

    public os0(Object[] objArr, int i, int i2, os0 os0Var, ps0 ps0Var) {
        objArr.getClass();
        this.a = objArr;
        this.b = i;
        this.c = i2;
        this.d = os0Var;
        this.e = ps0Var;
        ((AbstractList) this).modCount = ((AbstractList) ps0Var).modCount;
    }

    @Override // java.util.AbstractList, java.util.List
    public final void add(int i, Object obj) {
        j();
        i();
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.b(i, i2);
        h(this.b + i, obj);
    }

    @Override // java.util.AbstractList, java.util.List
    public final boolean addAll(int i, Collection collection) {
        collection.getClass();
        j();
        i();
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.b(i, i2);
        int size = collection.size();
        g(this.b + i, collection, size);
        return size > 0;
    }

    @Override // java.util.AbstractList, java.util.AbstractCollection, java.util.Collection, java.util.List
    public final void clear() {
        j();
        i();
        l(this.b, this.c);
    }

    @Override // defpackage.z
    public final int d() {
        i();
        return this.c;
    }

    @Override // defpackage.z
    public final Object e(int i) {
        j();
        i();
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.a(i, i2);
        return k(this.b + i);
    }

    @Override // java.util.AbstractList, java.util.Collection, java.util.List
    public final boolean equals(Object obj) {
        i();
        if (obj == this) {
            return true;
        }
        if (obj instanceof List) {
            List list = (List) obj;
            Object[] objArr = this.a;
            int i = this.c;
            if (i == list.size()) {
                for (int i2 = 0; i2 < i; i2++) {
                    if (im0.c(objArr[this.b + i2], list.get(i2))) {
                    }
                }
                return true;
            }
        }
        return false;
    }

    public final void g(int i, Collection collection, int i2) {
        ((AbstractList) this).modCount++;
        ps0 ps0Var = this.e;
        os0 os0Var = this.d;
        if (os0Var != null) {
            os0Var.g(i, collection, i2);
        } else {
            ps0 ps0Var2 = ps0.d;
            ps0Var.g(i, collection, i2);
        }
        this.a = ps0Var.a;
        this.c += i2;
    }

    @Override // java.util.AbstractList, java.util.List
    public final Object get(int i) {
        i();
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.a(i, i2);
        return this.a[this.b + i];
    }

    public final void h(int i, Object obj) {
        ((AbstractList) this).modCount++;
        ps0 ps0Var = this.e;
        os0 os0Var = this.d;
        if (os0Var != null) {
            os0Var.h(i, obj);
        } else {
            ps0 ps0Var2 = ps0.d;
            ps0Var.h(i, obj);
        }
        this.a = ps0Var.a;
        this.c++;
    }

    @Override // java.util.AbstractList, java.util.Collection, java.util.List
    public final int hashCode() {
        i();
        Object[] objArr = this.a;
        int i = this.c;
        int iHashCode = 1;
        for (int i2 = 0; i2 < i; i2++) {
            Object obj = objArr[this.b + i2];
            iHashCode = (iHashCode * 31) + (obj != null ? obj.hashCode() : 0);
        }
        return iHashCode;
    }

    public final void i() {
        if (((AbstractList) this.e).modCount != ((AbstractList) this).modCount) {
            throw new ConcurrentModificationException();
        }
    }

    @Override // java.util.AbstractList, java.util.List
    public final int indexOf(Object obj) {
        i();
        for (int i = 0; i < this.c; i++) {
            if (im0.c(this.a[this.b + i], obj)) {
                return i;
            }
        }
        return -1;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean isEmpty() {
        i();
        return this.c == 0;
    }

    @Override // java.util.AbstractList, java.util.AbstractCollection, java.util.Collection, java.lang.Iterable, java.util.List
    public final Iterator iterator() {
        return listIterator(0);
    }

    public final void j() {
        if (this.e.c) {
            kq0.g();
        }
    }

    public final Object k(int i) {
        Object objK;
        ((AbstractList) this).modCount++;
        os0 os0Var = this.d;
        if (os0Var != null) {
            objK = os0Var.k(i);
        } else {
            ps0 ps0Var = ps0.d;
            objK = this.e.k(i);
        }
        this.c--;
        return objK;
    }

    public final void l(int i, int i2) {
        if (i2 > 0) {
            ((AbstractList) this).modCount++;
        }
        os0 os0Var = this.d;
        if (os0Var != null) {
            os0Var.l(i, i2);
        } else {
            ps0 ps0Var = ps0.d;
            this.e.l(i, i2);
        }
        this.c -= i2;
    }

    @Override // java.util.AbstractList, java.util.List
    public final int lastIndexOf(Object obj) {
        i();
        for (int i = this.c - 1; i >= 0; i--) {
            if (im0.c(this.a[this.b + i], obj)) {
                return i;
            }
        }
        return -1;
    }

    @Override // java.util.AbstractList, java.util.List
    public final ListIterator listIterator(int i) {
        i();
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.b(i, i2);
        return new ns0(this, i);
    }

    public final int m(int i, int i2, Collection collection, boolean z) {
        int iM;
        os0 os0Var = this.d;
        if (os0Var != null) {
            iM = os0Var.m(i, i2, collection, z);
        } else {
            ps0 ps0Var = ps0.d;
            iM = this.e.m(i, i2, collection, z);
        }
        if (iM > 0) {
            ((AbstractList) this).modCount++;
        }
        this.c -= iM;
        return iM;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean remove(Object obj) {
        j();
        i();
        int iIndexOf = indexOf(obj);
        if (iIndexOf >= 0) {
            e(iIndexOf);
        }
        return iIndexOf >= 0;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean removeAll(Collection collection) {
        collection.getClass();
        j();
        i();
        return m(this.b, this.c, collection, false) > 0;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean retainAll(Collection collection) {
        collection.getClass();
        j();
        i();
        return m(this.b, this.c, collection, true) > 0;
    }

    @Override // java.util.AbstractList, java.util.List
    public final Object set(int i, Object obj) {
        j();
        i();
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.a(i, i2);
        Object[] objArr = this.a;
        int i3 = this.b + i;
        Object obj2 = objArr[i3];
        objArr[i3] = obj;
        return obj2;
    }

    @Override // java.util.AbstractList, java.util.List
    public final List subList(int i, int i2) {
        u uVar = y.Companion;
        int i3 = this.c;
        uVar.getClass();
        u.c(i, i2, i3);
        return new os0(this.a, this.b + i, i2 - i, this, this.e);
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final Object[] toArray(Object[] objArr) {
        objArr.getClass();
        i();
        int length = objArr.length;
        int i = this.c;
        Object[] objArr2 = this.a;
        int i2 = this.b;
        if (length < i) {
            Object[] objArrCopyOfRange = Arrays.copyOfRange(objArr2, i2, i + i2, objArr.getClass());
            objArrCopyOfRange.getClass();
            return objArrCopyOfRange;
        }
        nb.y(0, i2, i + i2, objArr2, objArr);
        int i3 = this.c;
        if (i3 < objArr.length) {
            objArr[i3] = null;
        }
        return objArr;
    }

    @Override // java.util.AbstractCollection
    public final String toString() {
        i();
        return pw2.l(this.a, this.b, this.c, this);
    }

    @Override // java.util.AbstractList, java.util.List
    public final ListIterator listIterator() {
        return listIterator(0);
    }

    @Override // java.util.AbstractList, java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean add(Object obj) {
        j();
        i();
        h(this.b + this.c, obj);
        return true;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean addAll(Collection collection) {
        collection.getClass();
        j();
        i();
        int size = collection.size();
        g(this.b + this.c, collection, size);
        return size > 0;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final Object[] toArray() {
        i();
        Object[] objArr = this.a;
        int i = this.c;
        int i2 = this.b;
        return nb.B(objArr, i2, i + i2);
    }
}
