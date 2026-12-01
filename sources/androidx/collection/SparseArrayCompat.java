package androidx.collection;

import defpackage.im0;
import defpackage.is;
import defpackage.nb;
import defpackage.qw;
import defpackage.vo;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class SparseArrayCompat<E> implements Cloneable {
    public /* synthetic */ boolean garbage;
    public /* synthetic */ int[] keys;
    public /* synthetic */ int size;
    public /* synthetic */ Object[] values;

    public SparseArrayCompat(int i) {
        if (i == 0) {
            this.keys = is.EMPTY_INTS;
            this.values = is.EMPTY_OBJECTS;
            return;
        }
        int i2 = i * 4;
        for (int i3 = 4; i3 < 32; i3++) {
            int i4 = (1 << i3) - 12;
            if (i2 <= i4) {
                i2 = i4;
                break;
            }
        }
        int i5 = i2 / 4;
        this.keys = new int[i5];
        this.values = new Object[i5];
    }

    public void append(int i, E e) {
        int i2 = this.size;
        if (i2 != 0 && i <= this.keys[i2 - 1]) {
            put(i, e);
            return;
        }
        if (this.garbage && i2 >= this.keys.length) {
            vo.g(this);
        }
        int i3 = this.size;
        if (i3 >= this.keys.length) {
            int i4 = (i3 + 1) * 4;
            for (int i5 = 4; i5 < 32; i5++) {
                int i6 = (1 << i5) - 12;
                if (i4 <= i6) {
                    i4 = i6;
                    break;
                }
            }
            int i7 = i4 / 4;
            this.keys = Arrays.copyOf(this.keys, i7);
            this.values = Arrays.copyOf(this.values, i7);
        }
        this.keys[i3] = i;
        this.values[i3] = e;
        this.size = i3 + 1;
    }

    public void clear() {
        int i = this.size;
        Object[] objArr = this.values;
        for (int i2 = 0; i2 < i; i2++) {
            objArr[i2] = null;
        }
        this.size = 0;
        this.garbage = false;
    }

    /* JADX INFO: renamed from: clone, reason: merged with bridge method [inline-methods] */
    public SparseArrayCompat<E> m0clone() throws CloneNotSupportedException {
        Object objClone = super.clone();
        objClone.getClass();
        SparseArrayCompat<E> sparseArrayCompat = (SparseArrayCompat) objClone;
        sparseArrayCompat.keys = (int[]) this.keys.clone();
        sparseArrayCompat.values = (Object[]) this.values.clone();
        return sparseArrayCompat;
    }

    public boolean containsKey(int i) {
        return indexOfKey(i) >= 0;
    }

    /* JADX WARN: Code duplicated, block: B:13:0x001a A[RETURN] */
    /* JADX WARN: Code duplicated, block: B:15:0x001c A[RETURN] */
    public boolean containsValue(E e) {
        if (this.garbage) {
            vo.g(this);
        }
        int i = this.size;
        int i2 = 0;
        while (i2 < i) {
            if (this.values[i2] == e) {
                if (i2 >= 0) {
                    return true;
                }
                return false;
            }
            i2++;
        }
        i2 = -1;
        if (i2 >= 0) {
            return true;
        }
        return false;
    }

    public void delete(int i) {
        remove(i);
    }

    public E get(int i) {
        E e;
        int iA = is.a(this.size, i, this.keys);
        if (iA < 0 || (e = (E) this.values[iA]) == vo.b) {
            return null;
        }
        return e;
    }

    public final boolean getIsEmpty() {
        return isEmpty();
    }

    public int indexOfKey(int i) {
        if (this.garbage) {
            vo.g(this);
        }
        return is.a(this.size, i, this.keys);
    }

    public int indexOfValue(E e) {
        if (this.garbage) {
            vo.g(this);
        }
        int i = this.size;
        for (int i2 = 0; i2 < i; i2++) {
            if (this.values[i2] == e) {
                return i2;
            }
        }
        return -1;
    }

    public boolean isEmpty() {
        return size() == 0;
    }

    public int keyAt(int i) {
        if (this.garbage) {
            vo.g(this);
        }
        if (i >= this.size || i < 0) {
            throw new ArrayIndexOutOfBoundsException();
        }
        return this.keys[i];
    }

    public void put(int i, E e) {
        int iA = is.a(this.size, i, this.keys);
        if (iA >= 0) {
            this.values[iA] = e;
            return;
        }
        int i2 = ~iA;
        int i3 = this.size;
        if (i2 < i3) {
            Object[] objArr = this.values;
            if (objArr[i2] == vo.b) {
                this.keys[i2] = i;
                objArr[i2] = e;
                return;
            }
        }
        if (this.garbage && i3 >= this.keys.length) {
            vo.g(this);
            i2 = ~is.a(this.size, i, this.keys);
        }
        int i4 = this.size;
        if (i4 >= this.keys.length) {
            int i5 = (i4 + 1) * 4;
            for (int i6 = 4; i6 < 32; i6++) {
                int i7 = (1 << i6) - 12;
                if (i5 <= i7) {
                    i5 = i7;
                    break;
                }
            }
            int i8 = i5 / 4;
            this.keys = Arrays.copyOf(this.keys, i8);
            this.values = Arrays.copyOf(this.values, i8);
        }
        int i9 = this.size;
        if (i9 - i2 != 0) {
            int[] iArr = this.keys;
            int i10 = i2 + 1;
            nb.z(i10, i2, iArr, iArr, i9);
            Object[] objArr2 = this.values;
            nb.y(i10, i2, this.size, objArr2, objArr2);
        }
        this.keys[i2] = i;
        this.values[i2] = e;
        this.size++;
    }

    /* JADX WARN: Code duplicated, block: B:12:0x0036  */
    /* JADX WARN: Code duplicated, block: B:19:0x0053  */
    /* JADX WARN: Code duplicated, block: B:22:0x005c  */
    /* JADX WARN: Code duplicated, block: B:25:0x0064 A[LOOP:1: B:20:0x0058->B:25:0x0064, LOOP_END] */
    /* JADX WARN: Code duplicated, block: B:29:0x007e  */
    /* JADX WARN: Code duplicated, block: B:38:0x0062 A[SYNTHETIC] */
    public void putAll(SparseArrayCompat<? extends E> sparseArrayCompat) {
        int i;
        int i2;
        int i3;
        int i4;
        int i5;
        sparseArrayCompat.getClass();
        int size = sparseArrayCompat.size();
        for (int i6 = 0; i6 < size; i6++) {
            int iKeyAt = sparseArrayCompat.keyAt(i6);
            E eValueAt = sparseArrayCompat.valueAt(i6);
            int iA = is.a(this.size, iKeyAt, this.keys);
            if (iA >= 0) {
                this.values[iA] = eValueAt;
            } else {
                int i7 = ~iA;
                int i8 = this.size;
                if (i7 < i8) {
                    Object[] objArr = this.values;
                    if (objArr[i7] == vo.b) {
                        this.keys[i7] = iKeyAt;
                        objArr[i7] = eValueAt;
                    } else {
                        if (this.garbage && i8 >= this.keys.length) {
                            vo.g(this);
                            i7 = ~is.a(this.size, iKeyAt, this.keys);
                        }
                        i = this.size;
                        if (i >= this.keys.length) {
                            i3 = (i + 1) * 4;
                            for (i4 = 4; i4 < 32; i4++) {
                                i5 = (1 << i4) - 12;
                                if (i3 <= i5) {
                                    i3 = i5;
                                    break;
                                }
                            }
                            int i9 = i3 / 4;
                            this.keys = Arrays.copyOf(this.keys, i9);
                            this.values = Arrays.copyOf(this.values, i9);
                        }
                        i2 = this.size;
                        if (i2 - i7 != 0) {
                            int[] iArr = this.keys;
                            int i10 = i7 + 1;
                            nb.z(i10, i7, iArr, iArr, i2);
                            Object[] objArr2 = this.values;
                            nb.y(i10, i7, this.size, objArr2, objArr2);
                        }
                        this.keys[i7] = iKeyAt;
                        this.values[i7] = eValueAt;
                        this.size++;
                    }
                } else {
                    if (this.garbage) {
                        vo.g(this);
                        i7 = ~is.a(this.size, iKeyAt, this.keys);
                    }
                    i = this.size;
                    if (i >= this.keys.length) {
                        i3 = (i + 1) * 4;
                        while (i4 < 32) {
                            i5 = (1 << i4) - 12;
                            if (i3 <= i5) {
                                i3 = i5;
                                break;
                            }
                        }
                        int i11 = i3 / 4;
                        this.keys = Arrays.copyOf(this.keys, i11);
                        this.values = Arrays.copyOf(this.values, i11);
                    }
                    i2 = this.size;
                    if (i2 - i7 != 0) {
                        int[] iArr2 = this.keys;
                        int i12 = i7 + 1;
                        nb.z(i12, i7, iArr2, iArr2, i2);
                        Object[] objArr3 = this.values;
                        nb.y(i12, i7, this.size, objArr3, objArr3);
                    }
                    this.keys[i7] = iKeyAt;
                    this.values[i7] = eValueAt;
                    this.size++;
                }
            }
        }
    }

    public E putIfAbsent(int i, E e) {
        E e2;
        int iA = is.a(this.size, i, this.keys);
        Object obj = vo.b;
        if (iA < 0 || (e2 = (E) this.values[iA]) == obj) {
            e2 = null;
        }
        if (e2 == null) {
            int iA2 = is.a(this.size, i, this.keys);
            if (iA2 >= 0) {
                this.values[iA2] = e;
                return e2;
            }
            int i2 = ~iA2;
            int i3 = this.size;
            if (i2 < i3) {
                Object[] objArr = this.values;
                if (objArr[i2] == obj) {
                    this.keys[i2] = i;
                    objArr[i2] = e;
                    return e2;
                }
            }
            if (this.garbage && i3 >= this.keys.length) {
                vo.g(this);
                i2 = ~is.a(this.size, i, this.keys);
            }
            int i4 = this.size;
            if (i4 >= this.keys.length) {
                int i5 = (i4 + 1) * 4;
                for (int i6 = 4; i6 < 32; i6++) {
                    int i7 = (1 << i6) - 12;
                    if (i5 <= i7) {
                        i5 = i7;
                        break;
                    }
                }
                int i8 = i5 / 4;
                this.keys = Arrays.copyOf(this.keys, i8);
                this.values = Arrays.copyOf(this.values, i8);
            }
            int i9 = this.size;
            if (i9 - i2 != 0) {
                int[] iArr = this.keys;
                int i10 = i2 + 1;
                nb.z(i10, i2, iArr, iArr, i9);
                Object[] objArr2 = this.values;
                nb.y(i10, i2, this.size, objArr2, objArr2);
            }
            this.keys[i2] = i;
            this.values[i2] = e;
            this.size++;
        }
        return e2;
    }

    public void remove(int i) {
        int iA = is.a(this.size, i, this.keys);
        if (iA >= 0) {
            Object[] objArr = this.values;
            Object obj = objArr[iA];
            Object obj2 = vo.b;
            if (obj != obj2) {
                objArr[iA] = obj2;
                this.garbage = true;
            }
        }
    }

    public void removeAt(int i) {
        Object[] objArr = this.values;
        Object obj = objArr[i];
        Object obj2 = vo.b;
        if (obj != obj2) {
            objArr[i] = obj2;
            this.garbage = true;
        }
    }

    public void removeAtRange(int i, int i2) {
        int iMin = Math.min(i2, i + i2);
        while (i < iMin) {
            removeAt(i);
            i++;
        }
    }

    public boolean replace(int i, E e, E e2) {
        int iIndexOfKey = indexOfKey(i);
        if (iIndexOfKey < 0 || !im0.c(this.values[iIndexOfKey], e)) {
            return false;
        }
        this.values[iIndexOfKey] = e2;
        return true;
    }

    public void setValueAt(int i, E e) {
        if (this.garbage) {
            vo.g(this);
        }
        this.values[i] = e;
    }

    public int size() {
        if (this.garbage) {
            vo.g(this);
        }
        return this.size;
    }

    public final String toString() {
        if (size() <= 0) {
            return "{}";
        }
        StringBuilder sb = new StringBuilder(this.size * 28);
        sb.append('{');
        int i = this.size;
        for (int i2 = 0; i2 < i; i2++) {
            if (i2 > 0) {
                sb.append(", ");
            }
            sb.append(keyAt(i2));
            sb.append('=');
            E eValueAt = valueAt(i2);
            if (eValueAt != this) {
                sb.append(eValueAt);
            } else {
                sb.append("(this Map)");
            }
        }
        sb.append('}');
        return sb.toString();
    }

    public E valueAt(int i) {
        if (this.garbage) {
            vo.g(this);
        }
        if (i >= this.size || i < 0) {
            throw new ArrayIndexOutOfBoundsException();
        }
        return (E) this.values[i];
    }

    public E get(int i, E e) {
        E e2;
        int iA = is.a(this.size, i, this.keys);
        return (iA < 0 || (e2 = (E) this.values[iA]) == vo.b) ? e : e2;
    }

    public boolean remove(int i, Object obj) {
        int iIndexOfKey = indexOfKey(i);
        if (iIndexOfKey < 0 || !im0.c(obj, valueAt(iIndexOfKey))) {
            return false;
        }
        removeAt(iIndexOfKey);
        return true;
    }

    public E replace(int i, E e) {
        int iIndexOfKey = indexOfKey(i);
        if (iIndexOfKey < 0) {
            return null;
        }
        Object[] objArr = this.values;
        E e2 = (E) objArr[iIndexOfKey];
        objArr[iIndexOfKey] = e;
        return e2;
    }

    public SparseArrayCompat() {
        this(0, 1, null);
    }

    public /* synthetic */ SparseArrayCompat(int i, int i2, qw qwVar) {
        this((i2 & 1) != 0 ? 10 : i);
    }
}
