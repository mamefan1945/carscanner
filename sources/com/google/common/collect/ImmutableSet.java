package com.google.common.collect;

import androidx.constraintlayout.core.widgets.analyzer.BasicMeasure;
import defpackage.a92;
import defpackage.aj2;
import defpackage.b2;
import defpackage.b43;
import defpackage.cs;
import defpackage.jj1;
import defpackage.lk0;
import defpackage.yv1;
import java.util.Arrays;
import java.util.Collection;
import java.util.Iterator;
import java.util.Objects;
import java.util.Set;
import java.util.SortedSet;
import java.util.stream.Collector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ImmutableSet<E> extends ImmutableCollection<E> implements Set<E> {
    public transient ImmutableList b;

    public static <E> Builder<E> builder() {
        return new Builder<>();
    }

    public static <E> Builder<E> builderWithExpectedSize(int i) {
        b43.e(i, "expectedSize");
        return new Builder<>(i, true);
    }

    public static <E> ImmutableSet<E> copyOf(Iterator<? extends E> it) {
        if (!it.hasNext()) {
            return of();
        }
        E next = it.next();
        return !it.hasNext() ? of((Object) next) : new Builder().add((Object) next).addAll((Iterator) it).build();
    }

    public static int i(int i) {
        int iMax = Math.max(i, 2);
        if (iMax < 751619276) {
            int iHighestOneBit = Integer.highestOneBit(iMax - 1) << 1;
            while (((double) iHighestOneBit) * 0.7d < iMax) {
                iHighestOneBit <<= 1;
            }
            return iHighestOneBit;
        }
        if (iMax < 1073741824) {
            return BasicMeasure.EXACTLY;
        }
        jj1.h("collection too large");
        return 0;
    }

    public static ImmutableSet j(int i, Object... objArr) {
        if (i == 0) {
            return of();
        }
        if (i == 1) {
            Object obj = objArr[0];
            Objects.requireNonNull(obj);
            return of(obj);
        }
        int i2 = i(i);
        Object[] objArr2 = new Object[i2];
        int i3 = i2 - 1;
        int i4 = 0;
        int i5 = 0;
        for (int i6 = 0; i6 < i; i6++) {
            Object obj2 = objArr[i6];
            if (obj2 == null) {
                cs.h(b2.j(i6, "at index "));
                return null;
            }
            int iHashCode = obj2.hashCode();
            int iL = aj2.l(iHashCode);
            while (true) {
                int i7 = iL & i3;
                Object obj3 = objArr2[i7];
                if (obj3 == null) {
                    objArr[i5] = obj2;
                    objArr2[i7] = obj2;
                    i4 += iHashCode;
                    i5++;
                    break;
                }
                if (obj3.equals(obj2)) {
                    break;
                }
                iL++;
            }
        }
        Arrays.fill(objArr, i5, i, (Object) null);
        if (i5 == 1) {
            Object obj4 = objArr[0];
            Objects.requireNonNull(obj4);
            return new yv1(obj4);
        }
        if (i(i5) < i2 / 2) {
            return j(i5, objArr);
        }
        int length = objArr.length;
        if (i5 < (length >> 1) + (length >> 2)) {
            objArr = Arrays.copyOf(objArr, i5);
        }
        return new g(i4, i3, i5, objArr, objArr2);
    }

    @SafeVarargs
    public static <E> ImmutableSet<E> of(E e, E e2, E e3, E e4, E e5, E e6, E... eArr) {
        if (!(eArr.length <= 2147483641)) {
            jj1.h("the total number of elements must fit in an int");
            return null;
        }
        int length = eArr.length + 6;
        Object[] objArr = new Object[length];
        objArr[0] = e;
        objArr[1] = e2;
        objArr[2] = e3;
        objArr[3] = e4;
        objArr[4] = e5;
        objArr[5] = e6;
        System.arraycopy(eArr, 0, objArr, 6, eArr.length);
        return j(length, objArr);
    }

    public static <E> Collector<E, ?, ImmutableSet<E>> toImmutableSet() {
        return a.b;
    }

    @Override // com.google.common.collect.ImmutableCollection
    public ImmutableList asList() {
        ImmutableList immutableList = this.b;
        if (immutableList != null) {
            return immutableList;
        }
        ImmutableList immutableListK = k();
        this.b = immutableListK;
        return immutableListK;
    }

    @Override // java.util.Collection, java.util.Set
    public boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if ((obj instanceof ImmutableSet) && (this instanceof g) && (((ImmutableSet) obj) instanceof g) && hashCode() != obj.hashCode()) {
            return false;
        }
        if (this != obj) {
            if (obj instanceof Set) {
                Set set = (Set) obj;
                try {
                    if (size() != set.size() || !containsAll(set)) {
                    }
                } catch (ClassCastException | NullPointerException unused) {
                }
            }
            return false;
        }
        return true;
    }

    @Override // java.util.Collection, java.util.Set
    public int hashCode() {
        Iterator<E> it = iterator();
        int i = 0;
        while (it.hasNext()) {
            E next = it.next();
            i = ~(~(i + (next != null ? next.hashCode() : 0)));
        }
        return i;
    }

    @Override // com.google.common.collect.ImmutableCollection, java.util.AbstractCollection, java.util.Collection, java.lang.Iterable
    public abstract a92 iterator();

    public ImmutableList k() {
        Object[] array = toArray();
        lk0 lk0Var = ImmutableList.b;
        return ImmutableList.i(array.length, array);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder<E> extends b {
        public Object[] d;
        public int e;

        public Builder(int i, boolean z) {
            super(i);
            if (z) {
                this.d = new Object[ImmutableSet.i(i)];
            }
        }

        @Override // com.google.common.collect.b, com.google.common.collect.ImmutableCollection.Builder
        public Builder<E> add(E e) {
            e.getClass();
            if (this.d != null) {
                int i = ImmutableSet.i(this.b);
                Object[] objArr = this.d;
                if (i <= objArr.length) {
                    Objects.requireNonNull(objArr);
                    int length = this.d.length - 1;
                    int iHashCode = e.hashCode();
                    int iL = aj2.l(iHashCode);
                    while (true) {
                        int i2 = iL & length;
                        Object[] objArr2 = this.d;
                        Object obj = objArr2[i2];
                        if (obj == null) {
                            objArr2[i2] = e;
                            this.e += iHashCode;
                            super.add((Object) e);
                            return this;
                        }
                        if (obj.equals(e)) {
                            return this;
                        }
                        iL = i2 + 1;
                    }
                }
            }
            this.d = null;
            super.add((Object) e);
            return this;
        }

        @Override // com.google.common.collect.b, com.google.common.collect.ImmutableCollection.Builder
        public Builder<E> addAll(Iterable<? extends E> iterable) {
            iterable.getClass();
            if (this.d == null) {
                super.addAll((Iterable) iterable);
                return this;
            }
            Iterator<? extends E> it = iterable.iterator();
            while (it.hasNext()) {
                add((Object) it.next());
            }
            return this;
        }

        @Override // com.google.common.collect.ImmutableCollection.Builder
        public ImmutableSet<E> build() {
            ImmutableSet<E> immutableSetJ;
            int i = this.b;
            if (i == 0) {
                return ImmutableSet.of();
            }
            if (i == 1) {
                Object obj = this.a[0];
                Objects.requireNonNull(obj);
                return ImmutableSet.of(obj);
            }
            if (this.d == null || ImmutableSet.i(i) != this.d.length) {
                immutableSetJ = ImmutableSet.j(this.b, this.a);
                this.b = immutableSetJ.size();
            } else {
                int i2 = this.b;
                Object[] objArrCopyOf = this.a;
                int length = objArrCopyOf.length;
                if (i2 < (length >> 1) + (length >> 2)) {
                    objArrCopyOf = Arrays.copyOf(objArrCopyOf, i2);
                }
                int i3 = this.e;
                Object[] objArr = this.d;
                immutableSetJ = new g(i3, objArr.length - 1, this.b, objArrCopyOf, objArr);
            }
            this.c = true;
            this.d = null;
            return immutableSetJ;
        }

        public Builder() {
            super(4);
        }

        @Override // com.google.common.collect.ImmutableCollection.Builder
        public Builder<E> addAll(Iterator<? extends E> it) {
            it.getClass();
            while (it.hasNext()) {
                add((Object) it.next());
            }
            return this;
        }

        @Override // com.google.common.collect.ImmutableCollection.Builder
        public Builder<E> add(E... eArr) {
            if (this.d != null) {
                for (E e : eArr) {
                    add((Object) e);
                }
                return this;
            }
            addAll(eArr, eArr.length);
            return this;
        }
    }

    public static <E> ImmutableSet<E> copyOf(Iterable<? extends E> iterable) {
        if (iterable instanceof Collection) {
            return copyOf((Collection) iterable);
        }
        return copyOf(iterable.iterator());
    }

    public static <E> ImmutableSet<E> copyOf(Collection<? extends E> collection) {
        if ((collection instanceof ImmutableSet) && !(collection instanceof SortedSet)) {
            ImmutableSet<E> immutableSet = (ImmutableSet) collection;
            if (!immutableSet.h()) {
                return immutableSet;
            }
        }
        Object[] array = collection.toArray();
        return j(array.length, array);
    }

    public static <E> ImmutableSet<E> of(E e) {
        return new yv1(e);
    }

    public static <E> ImmutableSet<E> of(E e, E e2) {
        return j(2, e, e2);
    }

    public static <E> ImmutableSet<E> copyOf(E[] eArr) {
        int length = eArr.length;
        if (length == 0) {
            return of();
        }
        if (length != 1) {
            return j(eArr.length, (Object[]) eArr.clone());
        }
        return of((Object) eArr[0]);
    }

    public static <E> ImmutableSet<E> of(E e, E e2, E e3) {
        return j(3, e, e2, e3);
    }

    public static <E> ImmutableSet<E> of(E e, E e2, E e3, E e4) {
        return j(4, e, e2, e3, e4);
    }

    public static <E> ImmutableSet<E> of(E e, E e2, E e3, E e4, E e5) {
        return j(5, e, e2, e3, e4, e5);
    }

    public static <E> ImmutableSet<E> of() {
        return g.i;
    }
}
