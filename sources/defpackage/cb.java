package defpackage;

import java.lang.reflect.Array;
import java.util.AbstractList;
import java.util.Arrays;
import java.util.Collection;
import java.util.Iterator;
import java.util.NoSuchElementException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cb extends z {
    public static final bb Companion = new bb();
    public static final Object[] d = new Object[0];
    public int a;
    public Object[] b;
    public int c;

    public cb(int i) {
        Object[] objArr;
        if (i == 0) {
            objArr = d;
        } else {
            if (i <= 0) {
                jj1.h(b2.j(i, "Illegal Capacity: "));
                throw null;
            }
            objArr = new Object[i];
        }
        this.b = objArr;
    }

    @Override // java.util.AbstractList, java.util.List
    public final void add(int i, Object obj) {
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.b(i, i2);
        if (i == this.c) {
            addLast(obj);
            return;
        }
        if (i == 0) {
            addFirst(obj);
            return;
        }
        n();
        g(this.c + 1);
        int iM = m(this.a + i);
        int i3 = this.c;
        if (i < ((i3 + 1) >> 1)) {
            int length = iM == 0 ? this.b.length - 1 : iM - 1;
            int i4 = this.a;
            int length2 = i4 == 0 ? this.b.length - 1 : i4 - 1;
            Object[] objArr = this.b;
            if (length >= i4) {
                objArr[length2] = objArr[i4];
                nb.y(i4, i4 + 1, length + 1, objArr, objArr);
            } else {
                nb.y(i4 - 1, i4, objArr.length, objArr, objArr);
                Object[] objArr2 = this.b;
                objArr2[objArr2.length - 1] = objArr2[0];
                nb.y(0, 1, length + 1, objArr2, objArr2);
            }
            this.b[length] = obj;
            this.a = length2;
        } else {
            int iM2 = m(i3 + this.a);
            Object[] objArr3 = this.b;
            if (iM < iM2) {
                nb.y(iM + 1, iM, iM2, objArr3, objArr3);
            } else {
                nb.y(1, 0, iM2, objArr3, objArr3);
                Object[] objArr4 = this.b;
                objArr4[0] = objArr4[objArr4.length - 1];
                nb.y(iM + 1, iM, objArr4.length - 1, objArr4, objArr4);
            }
            this.b[iM] = obj;
        }
        this.c++;
    }

    @Override // java.util.AbstractList, java.util.List
    public final boolean addAll(int i, Collection collection) {
        collection.getClass();
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.b(i, i2);
        if (collection.isEmpty()) {
            return false;
        }
        if (i == this.c) {
            return addAll(collection);
        }
        n();
        g(collection.size() + this.c);
        int iM = m(this.c + this.a);
        int iM2 = m(this.a + i);
        int size = collection.size();
        if (i >= ((this.c + 1) >> 1)) {
            int i3 = iM2 + size;
            Object[] objArr = this.b;
            if (iM2 < iM) {
                int i4 = size + iM;
                if (i4 <= objArr.length) {
                    nb.y(i3, iM2, iM, objArr, objArr);
                } else if (i3 >= objArr.length) {
                    nb.y(i3 - objArr.length, iM2, iM, objArr, objArr);
                } else {
                    int length = iM - (i4 - objArr.length);
                    nb.y(0, length, iM, objArr, objArr);
                    Object[] objArr2 = this.b;
                    nb.y(i3, iM2, length, objArr2, objArr2);
                }
            } else {
                nb.y(size, 0, iM, objArr, objArr);
                Object[] objArr3 = this.b;
                if (i3 >= objArr3.length) {
                    nb.y(i3 - objArr3.length, iM2, objArr3.length, objArr3, objArr3);
                } else {
                    nb.y(0, objArr3.length - size, objArr3.length, objArr3, objArr3);
                    Object[] objArr4 = this.b;
                    nb.y(i3, iM2, objArr4.length - size, objArr4, objArr4);
                }
            }
            f(iM2, collection);
            return true;
        }
        int i5 = this.a;
        int length2 = i5 - size;
        Object[] objArr5 = this.b;
        if (iM2 < i5) {
            nb.y(length2, i5, objArr5.length, objArr5, objArr5);
            Object[] objArr6 = this.b;
            if (size >= iM2) {
                nb.y(objArr6.length - size, 0, iM2, objArr6, objArr6);
            } else {
                nb.y(objArr6.length - size, 0, size, objArr6, objArr6);
                Object[] objArr7 = this.b;
                nb.y(0, size, iM2, objArr7, objArr7);
            }
        } else if (length2 >= 0) {
            nb.y(length2, i5, iM2, objArr5, objArr5);
        } else {
            length2 += objArr5.length;
            int i6 = iM2 - i5;
            int length3 = objArr5.length - length2;
            if (length3 >= i6) {
                nb.y(length2, i5, iM2, objArr5, objArr5);
            } else {
                nb.y(length2, i5, i5 + length3, objArr5, objArr5);
                Object[] objArr8 = this.b;
                nb.y(0, this.a + length3, iM2, objArr8, objArr8);
            }
        }
        this.a = length2;
        f(k(iM2 - size), collection);
        return true;
    }

    public final void addFirst(Object obj) {
        n();
        g(this.c + 1);
        int length = this.a;
        if (length == 0) {
            length = this.b.length;
        }
        int i = length - 1;
        this.a = i;
        this.b[i] = obj;
        this.c++;
    }

    public final void addLast(Object obj) {
        n();
        g(this.c + 1);
        this.b[m(this.c + this.a)] = obj;
        this.c++;
    }

    @Override // java.util.AbstractList, java.util.AbstractCollection, java.util.Collection, java.util.List
    public final void clear() {
        if (!isEmpty()) {
            n();
            l(this.a, m(this.c + this.a));
        }
        this.a = 0;
        this.c = 0;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean contains(Object obj) {
        return indexOf(obj) != -1;
    }

    @Override // defpackage.z
    public final int d() {
        return this.c;
    }

    @Override // defpackage.z
    public final Object e(int i) {
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.a(i, i2);
        if (i == d() - 1) {
            return removeLast();
        }
        if (i == 0) {
            return removeFirst();
        }
        n();
        int iM = m(this.a + i);
        Object[] objArr = this.b;
        Object obj = objArr[iM];
        int i3 = this.c >> 1;
        int i4 = this.a;
        if (i < i3) {
            if (iM >= i4) {
                nb.y(i4 + 1, i4, iM, objArr, objArr);
            } else {
                nb.y(1, 0, iM, objArr, objArr);
                Object[] objArr2 = this.b;
                objArr2[0] = objArr2[objArr2.length - 1];
                int i5 = this.a;
                nb.y(i5 + 1, i5, objArr2.length - 1, objArr2, objArr2);
            }
            Object[] objArr3 = this.b;
            int i6 = this.a;
            objArr3[i6] = null;
            this.a = i(i6);
        } else {
            int iM2 = m((d() - 1) + i4);
            Object[] objArr4 = this.b;
            if (iM <= iM2) {
                nb.y(iM, iM + 1, iM2 + 1, objArr4, objArr4);
            } else {
                nb.y(iM, iM + 1, objArr4.length, objArr4, objArr4);
                Object[] objArr5 = this.b;
                objArr5[objArr5.length - 1] = objArr5[0];
                nb.y(0, 1, iM2 + 1, objArr5, objArr5);
            }
            this.b[iM2] = null;
        }
        this.c--;
        return obj;
    }

    public final void f(int i, Collection collection) {
        Iterator it = collection.iterator();
        int length = this.b.length;
        while (i < length && it.hasNext()) {
            this.b[i] = it.next();
            i++;
        }
        int i2 = this.a;
        for (int i3 = 0; i3 < i2 && it.hasNext(); i3++) {
            this.b[i3] = it.next();
        }
        this.c = collection.size() + this.c;
    }

    public final Object first() {
        if (isEmpty()) {
            throw new NoSuchElementException("ArrayDeque is empty.");
        }
        return this.b[this.a];
    }

    public final void g(int i) {
        if (i < 0) {
            my1.k("Deque is too big.");
            return;
        }
        Object[] objArr = this.b;
        if (i <= objArr.length) {
            return;
        }
        if (objArr == d) {
            if (i < 10) {
                i = 10;
            }
            this.b = new Object[i];
            return;
        }
        u uVar = y.Companion;
        int length = objArr.length;
        uVar.getClass();
        Object[] objArr2 = new Object[u.d(length, i)];
        Object[] objArr3 = this.b;
        nb.y(0, this.a, objArr3.length, objArr3, objArr2);
        Object[] objArr4 = this.b;
        int length2 = objArr4.length;
        int i2 = this.a;
        nb.y(length2 - i2, 0, i2, objArr4, objArr2);
        this.a = 0;
        this.b = objArr2;
    }

    @Override // java.util.AbstractList, java.util.List
    public final Object get(int i) {
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.a(i, i2);
        return this.b[m(this.a + i)];
    }

    public final Object h() {
        if (isEmpty()) {
            return null;
        }
        return this.b[this.a];
    }

    public final int i(int i) {
        if (i == this.b.length - 1) {
            return 0;
        }
        return i + 1;
    }

    @Override // java.util.AbstractList, java.util.List
    public final int indexOf(Object obj) {
        int i;
        int iM = m(this.c + this.a);
        int length = this.a;
        if (length < iM) {
            while (length < iM) {
                if (im0.c(obj, this.b[length])) {
                    i = this.a;
                } else {
                    length++;
                }
            }
            return -1;
        }
        if (isEmpty() || (length = this.a) < iM) {
            return -1;
        }
        int length2 = this.b.length;
        while (length < length2) {
            if (im0.c(obj, this.b[length])) {
                i = this.a;
            } else {
                length++;
            }
        }
        for (int i2 = 0; i2 < iM; i2++) {
            if (im0.c(obj, this.b[i2])) {
                length = i2 + this.b.length;
                i = this.a;
            }
        }
        return -1;
        return length - i;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean isEmpty() {
        return d() == 0;
    }

    public final Object j() {
        if (isEmpty()) {
            return null;
        }
        return this.b[m((d() - 1) + this.a)];
    }

    public final int k(int i) {
        return i < 0 ? i + this.b.length : i;
    }

    public final void l(int i, int i2) {
        Object[] objArr = this.b;
        if (i < i2) {
            Arrays.fill(objArr, i, i2, (Object) null);
        } else {
            Arrays.fill(objArr, i, objArr.length, (Object) null);
            Arrays.fill(this.b, 0, i2, (Object) null);
        }
    }

    public final Object last() {
        if (isEmpty()) {
            throw new NoSuchElementException("ArrayDeque is empty.");
        }
        return this.b[m((d() - 1) + this.a)];
    }

    @Override // java.util.AbstractList, java.util.List
    public final int lastIndexOf(Object obj) {
        Object[] objArr;
        int length;
        int i;
        int iM = m(this.c + this.a);
        int i2 = this.a;
        if (i2 < iM) {
            length = iM - 1;
            if (i2 <= length) {
                while (!im0.c(obj, this.b[length])) {
                    if (length != i2) {
                        length--;
                    }
                }
                i = this.a;
                return length - i;
            }
            return -1;
        }
        if (!isEmpty() && this.a >= iM) {
            do {
                iM--;
                objArr = this.b;
                if (-1 >= iM) {
                    length = objArr.length - 1;
                    int i3 = this.a;
                    if (i3 <= length) {
                        while (!im0.c(obj, this.b[length])) {
                            if (length != i3) {
                                length--;
                            }
                        }
                        i = this.a;
                    }
                }
                return length - i;
            } while (!im0.c(obj, objArr[iM]));
            length = iM + this.b.length;
            i = this.a;
            return length - i;
        }
        return -1;
    }

    public final int m(int i) {
        Object[] objArr = this.b;
        return i >= objArr.length ? i - objArr.length : i;
    }

    public final void n() {
        ((AbstractList) this).modCount++;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean remove(Object obj) {
        int iIndexOf = indexOf(obj);
        if (iIndexOf == -1) {
            return false;
        }
        e(iIndexOf);
        return true;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean removeAll(Collection collection) {
        int iM;
        Object[] objArr;
        collection.getClass();
        boolean z = false;
        z = false;
        z = false;
        if (!isEmpty() && this.b.length != 0) {
            int iM2 = m(this.c + this.a);
            int i = this.a;
            if (i < iM2) {
                iM = i;
                while (true) {
                    objArr = this.b;
                    if (i >= iM2) {
                        break;
                    }
                    Object obj = objArr[i];
                    if (collection.contains(obj)) {
                        z = true;
                    } else {
                        this.b[iM] = obj;
                        iM++;
                    }
                    i++;
                }
                Arrays.fill(objArr, iM, iM2, (Object) null);
            } else {
                int length = this.b.length;
                boolean z2 = false;
                int i2 = i;
                while (i < length) {
                    Object[] objArr2 = this.b;
                    Object obj2 = objArr2[i];
                    objArr2[i] = null;
                    if (collection.contains(obj2)) {
                        z2 = true;
                    } else {
                        this.b[i2] = obj2;
                        i2++;
                    }
                    i++;
                }
                iM = m(i2);
                for (int i3 = 0; i3 < iM2; i3++) {
                    Object[] objArr3 = this.b;
                    Object obj3 = objArr3[i3];
                    objArr3[i3] = null;
                    if (collection.contains(obj3)) {
                        z2 = true;
                    } else {
                        this.b[iM] = obj3;
                        iM = i(iM);
                    }
                }
                z = z2;
            }
            if (z) {
                n();
                this.c = k(iM - this.a);
            }
        }
        return z;
    }

    public final Object removeFirst() {
        if (isEmpty()) {
            throw new NoSuchElementException("ArrayDeque is empty.");
        }
        n();
        Object[] objArr = this.b;
        int i = this.a;
        Object obj = objArr[i];
        objArr[i] = null;
        this.a = i(i);
        this.c--;
        return obj;
    }

    public final Object removeLast() {
        if (isEmpty()) {
            throw new NoSuchElementException("ArrayDeque is empty.");
        }
        n();
        int iM = m((d() - 1) + this.a);
        Object[] objArr = this.b;
        Object obj = objArr[iM];
        objArr[iM] = null;
        this.c--;
        return obj;
    }

    @Override // java.util.AbstractList
    public final void removeRange(int i, int i2) {
        u uVar = y.Companion;
        int i3 = this.c;
        uVar.getClass();
        u.c(i, i2, i3);
        int i4 = i2 - i;
        if (i4 == 0) {
            return;
        }
        if (i4 == this.c) {
            clear();
            return;
        }
        if (i4 == 1) {
            e(i);
            return;
        }
        n();
        int i5 = this.c - i2;
        int i6 = this.a;
        int i7 = this.a;
        if (i < i5) {
            int iM = m((i - 1) + i6);
            int iM2 = m((i2 - 1) + i7);
            while (i > 0) {
                int i8 = iM + 1;
                int iMin = Math.min(i, Math.min(i8, iM2 + 1));
                Object[] objArr = this.b;
                int i9 = iM2 - iMin;
                int i10 = iM - iMin;
                nb.y(i9 + 1, i10 + 1, i8, objArr, objArr);
                iM = k(i10);
                iM2 = k(i9);
                i -= iMin;
            }
            int iM3 = m(this.a + i4);
            l(this.a, iM3);
            this.a = iM3;
        } else {
            int iM4 = m(i6 + i2);
            int iM5 = m(i7 + i);
            int i11 = this.c;
            while (true) {
                i11 -= i2;
                if (i11 <= 0) {
                    break;
                }
                Object[] objArr2 = this.b;
                i2 = Math.min(i11, Math.min(objArr2.length - iM4, objArr2.length - iM5));
                Object[] objArr3 = this.b;
                int i12 = iM4 + i2;
                nb.y(iM5, iM4, i12, objArr3, objArr3);
                iM4 = m(i12);
                iM5 = m(iM5 + i2);
            }
            int iM6 = m(this.c + this.a);
            l(k(iM6 - i4), iM6);
        }
        this.c -= i4;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean retainAll(Collection collection) {
        int iM;
        Object[] objArr;
        collection.getClass();
        boolean z = false;
        z = false;
        z = false;
        if (!isEmpty() && this.b.length != 0) {
            int iM2 = m(this.c + this.a);
            int i = this.a;
            if (i < iM2) {
                iM = i;
                while (true) {
                    objArr = this.b;
                    if (i >= iM2) {
                        break;
                    }
                    Object obj = objArr[i];
                    if (collection.contains(obj)) {
                        this.b[iM] = obj;
                        iM++;
                    } else {
                        z = true;
                    }
                    i++;
                }
                Arrays.fill(objArr, iM, iM2, (Object) null);
            } else {
                int length = this.b.length;
                boolean z2 = false;
                int i2 = i;
                while (i < length) {
                    Object[] objArr2 = this.b;
                    Object obj2 = objArr2[i];
                    objArr2[i] = null;
                    if (collection.contains(obj2)) {
                        this.b[i2] = obj2;
                        i2++;
                    } else {
                        z2 = true;
                    }
                    i++;
                }
                iM = m(i2);
                for (int i3 = 0; i3 < iM2; i3++) {
                    Object[] objArr3 = this.b;
                    Object obj3 = objArr3[i3];
                    objArr3[i3] = null;
                    if (collection.contains(obj3)) {
                        this.b[iM] = obj3;
                        iM = i(iM);
                    } else {
                        z2 = true;
                    }
                }
                z = z2;
            }
            if (z) {
                n();
                this.c = k(iM - this.a);
            }
        }
        return z;
    }

    @Override // java.util.AbstractList, java.util.List
    public final Object set(int i, Object obj) {
        u uVar = y.Companion;
        int i2 = this.c;
        uVar.getClass();
        u.a(i, i2);
        int iM = m(this.a + i);
        Object[] objArr = this.b;
        Object obj2 = objArr[iM];
        objArr[iM] = obj;
        return obj2;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final Object[] toArray(Object[] objArr) {
        objArr.getClass();
        int length = objArr.length;
        int i = this.c;
        if (length < i) {
            Object objNewInstance = Array.newInstance(objArr.getClass().getComponentType(), i);
            objNewInstance.getClass();
            objArr = (Object[]) objNewInstance;
        }
        int iM = m(this.c + this.a);
        int i2 = this.a;
        if (i2 < iM) {
            nb.A(i2, iM, 2, this.b, objArr);
        } else if (!isEmpty()) {
            Object[] objArr2 = this.b;
            nb.y(0, this.a, objArr2.length, objArr2, objArr);
            Object[] objArr3 = this.b;
            nb.y(objArr3.length - this.a, 0, iM, objArr3, objArr);
        }
        int i3 = this.c;
        if (i3 < objArr.length) {
            objArr[i3] = null;
        }
        return objArr;
    }

    public cb() {
        this.b = d;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final Object[] toArray() {
        return toArray(new Object[d()]);
    }

    @Override // java.util.AbstractList, java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean add(Object obj) {
        addLast(obj);
        return true;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final boolean addAll(Collection collection) {
        collection.getClass();
        if (collection.isEmpty()) {
            return false;
        }
        n();
        g(collection.size() + this.c);
        f(m(this.c + this.a), collection);
        return true;
    }
}
