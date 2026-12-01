package com.google.common.collect;

import com.google.common.collect.ImmutableMap;
import com.google.errorprone.annotations.DoNotMock;
import defpackage.b43;
import defpackage.cs;
import defpackage.gi0;
import defpackage.kp;
import defpackage.mk1;
import defpackage.my1;
import defpackage.nk1;
import defpackage.no;
import defpackage.ok1;
import defpackage.oo;
import defpackage.po;
import defpackage.r91;
import defpackage.xh;
import java.io.Serializable;
import java.util.AbstractMap;
import java.util.Arrays;
import java.util.BitSet;
import java.util.Collection;
import java.util.Comparator;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Map;
import java.util.Objects;
import java.util.SortedMap;
import java.util.function.BiConsumer;
import java.util.function.BinaryOperator;
import java.util.function.Function;
import java.util.stream.Collector;
import java.util.stream.Collectors;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@DoNotMock
public abstract class ImmutableMap<K, V> implements Map<K, V>, Serializable {
    public transient ImmutableSet a;
    public transient ImmutableSet b;
    public transient ImmutableCollection c;

    public static <K, V> Builder<K, V> builder() {
        return new Builder<>();
    }

    public static <K, V> Builder<K, V> builderWithExpectedSize(int i) {
        b43.e(i, "expectedSize");
        return new Builder<>(i);
    }

    public static <K, V> ImmutableMap<K, V> copyOf(Iterable<? extends Map.Entry<? extends K, ? extends V>> iterable) {
        Builder builder = new Builder(iterable instanceof Collection ? ((Collection) iterable).size() : 4);
        builder.putAll(iterable);
        return builder.build();
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v, K k2, V v2, K k3, V v3, K k4, V v4, K k5, V v5, K k6, V v6, K k7, V v7, K k8, V v8, K k9, V v9, K k10, V v10) {
        b43.d(k, v);
        b43.d(k2, v2);
        b43.d(k3, v3);
        b43.d(k4, v4);
        b43.d(k5, v5);
        b43.d(k6, v6);
        b43.d(k7, v7);
        b43.d(k8, v8);
        b43.d(k9, v9);
        b43.d(k10, v10);
        return f.d(10, new Object[]{k, v, k2, v2, k3, v3, k4, v4, k5, v5, k6, v6, k7, v7, k8, v8, k9, v9, k10, v10}, null);
    }

    @SafeVarargs
    public static <K, V> ImmutableMap<K, V> ofEntries(Map.Entry<? extends K, ? extends V>... entryArr) {
        return copyOf(Arrays.asList(entryArr));
    }

    /* JADX WARN: Type inference failed for: r1v1, types: [qo] */
    public static <T, K, V> Collector<T, ?, ImmutableMap<K, V>> toImmutableMap(final Function<? super T, ? extends K> function, final Function<? super T, ? extends V> function2) {
        Collector collector = a.a;
        function.getClass();
        function2.getClass();
        return Collector.of(new po((byte) 1), new BiConsumer() { // from class: qo
            @Override // java.util.function.BiConsumer
            public final void accept(Object obj, Object obj2) {
                ((ImmutableMap.Builder) obj).put(function.apply(obj2), function2.apply(obj2));
            }
        }, new no((byte) 3), new oo((byte) 3), new Collector.Characteristics[0]);
    }

    public abstract mk1 a();

    public abstract nk1 b();

    public abstract ok1 c();

    @Override // java.util.Map
    @Deprecated
    public final void clear() {
        throw new UnsupportedOperationException();
    }

    @Override // java.util.Map
    public boolean containsKey(Object obj) {
        return get(obj) != null;
    }

    @Override // java.util.Map
    public boolean containsValue(Object obj) {
        return values().contains(obj);
    }

    @Override // java.util.Map
    public ImmutableSet<Map.Entry<K, V>> entrySet() {
        ImmutableSet<Map.Entry<K, V>> immutableSet = this.a;
        if (immutableSet != null) {
            return immutableSet;
        }
        mk1 mk1VarA = a();
        this.a = mk1VarA;
        return mk1VarA;
    }

    @Override // java.util.Map
    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof Map) {
            return entrySet().equals(((Map) obj).entrySet());
        }
        return false;
    }

    @Override // java.util.Map
    public abstract V get(Object obj);

    @Override // java.util.Map
    public final V getOrDefault(Object obj, V v) {
        V v2 = get(obj);
        return v2 != null ? v2 : v;
    }

    @Override // java.util.Map
    public final int hashCode() {
        Iterator<Map.Entry<K, V>> it = entrySet().iterator();
        int i = 0;
        while (it.hasNext()) {
            Map.Entry<K, V> next = it.next();
            i = ~(~(i + (next != null ? next.hashCode() : 0)));
        }
        return i;
    }

    @Override // java.util.Map
    public boolean isEmpty() {
        return size() == 0;
    }

    @Override // java.util.Map
    public ImmutableSet<K> keySet() {
        ImmutableSet<K> immutableSet = this.b;
        if (immutableSet != null) {
            return immutableSet;
        }
        nk1 nk1VarB = b();
        this.b = nk1VarB;
        return nk1VarB;
    }

    @Override // java.util.Map
    @Deprecated
    public final V put(K k, V v) {
        throw new UnsupportedOperationException();
    }

    @Override // java.util.Map
    @Deprecated
    public final void putAll(Map<? extends K, ? extends V> map) {
        throw new UnsupportedOperationException();
    }

    @Override // java.util.Map
    @Deprecated
    public final V remove(Object obj) {
        throw new UnsupportedOperationException();
    }

    public final String toString() {
        int size = size();
        b43.e(size, "size");
        StringBuilder sb = new StringBuilder((int) Math.min(((long) size) * 8, 1073741824L));
        sb.append('{');
        boolean z = true;
        for (Map.Entry<K, V> entry : entrySet()) {
            if (!z) {
                sb.append(", ");
            }
            sb.append(entry.getKey());
            sb.append('=');
            sb.append(entry.getValue());
            z = false;
        }
        sb.append('}');
        return sb.toString();
    }

    @Override // java.util.Map
    public ImmutableCollection<V> values() {
        ImmutableCollection<V> immutableCollection = this.c;
        if (immutableCollection != null) {
            return immutableCollection;
        }
        ok1 ok1VarC = c();
        this.c = ok1VarC;
        return ok1VarC;
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v) {
        b43.d(k, v);
        return f.d(1, new Object[]{k, v}, null);
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    @DoNotMock
    public static class Builder<K, V> {
        public Comparator a;
        public Object[] b;
        public int c;
        public boolean d;
        public c e;

        public Builder(int i) {
            this.b = new Object[i * 2];
            this.c = 0;
            this.d = false;
        }

        private ImmutableMap<K, V> build(boolean z) {
            Object[] objArr;
            c cVar;
            c cVar2;
            if (z && (cVar2 = this.e) != null) {
                throw cVar2.a();
            }
            int length = this.c;
            if (this.a == null) {
                objArr = this.b;
            } else {
                if (this.d) {
                    this.b = Arrays.copyOf(this.b, length * 2);
                }
                objArr = this.b;
                if (!z) {
                    int i = this.c;
                    HashSet hashSet = new HashSet();
                    BitSet bitSet = new BitSet();
                    for (int i2 = i - 1; i2 >= 0; i2--) {
                        Object obj = objArr[i2 * 2];
                        Objects.requireNonNull(obj);
                        if (!hashSet.add(obj)) {
                            bitSet.set(i2);
                        }
                    }
                    if (!bitSet.isEmpty()) {
                        Object[] objArr2 = new Object[(i - bitSet.cardinality()) * 2];
                        int i3 = 0;
                        int i4 = 0;
                        while (i3 < i * 2) {
                            if (bitSet.get(i3 >>> 1)) {
                                i3 += 2;
                            } else {
                                int i5 = i4 + 1;
                                int i6 = i3 + 1;
                                Object obj2 = objArr[i3];
                                Objects.requireNonNull(obj2);
                                objArr2[i4] = obj2;
                                i4 += 2;
                                i3 += 2;
                                Object obj3 = objArr[i6];
                                Objects.requireNonNull(obj3);
                                objArr2[i5] = obj3;
                            }
                        }
                        objArr = objArr2;
                    }
                    if (objArr.length < this.b.length) {
                        length = objArr.length >>> 1;
                    }
                }
                Comparator comparator = this.a;
                Map.Entry[] entryArr = new Map.Entry[length];
                for (int i7 = 0; i7 < length; i7++) {
                    int i8 = i7 * 2;
                    Object obj4 = objArr[i8];
                    Objects.requireNonNull(obj4);
                    Object obj5 = objArr[i8 + 1];
                    Objects.requireNonNull(obj5);
                    entryArr[i7] = new AbstractMap.SimpleImmutableEntry(obj4, obj5);
                }
                Arrays.sort(entryArr, 0, length, new xh(new gi0((byte) 21), comparator instanceof r91 ? (r91) comparator : new kp(comparator)));
                for (int i9 = 0; i9 < length; i9++) {
                    int i10 = i9 * 2;
                    objArr[i10] = entryArr[i9].getKey();
                    objArr[i10 + 1] = entryArr[i9].getValue();
                }
            }
            this.d = true;
            f fVarD = f.d(length, objArr, this);
            if (!z || (cVar = this.e) == null) {
                return fVarD;
            }
            throw cVar.a();
        }

        public final void a(int i) {
            int i2 = i * 2;
            Object[] objArr = this.b;
            if (i2 > objArr.length) {
                this.b = Arrays.copyOf(objArr, ImmutableCollection.Builder.a(objArr.length, i2));
                this.d = false;
            }
        }

        public ImmutableMap<K, V> buildKeepingLast() {
            return build(false);
        }

        public ImmutableMap<K, V> buildOrThrow() {
            return build(true);
        }

        public Builder<K, V> orderEntriesByValue(Comparator<? super V> comparator) {
            if (!(this.a == null)) {
                my1.k("valueComparator was already set");
                return null;
            }
            if (comparator != null) {
                this.a = comparator;
                return this;
            }
            cs.h("valueComparator");
            return null;
        }

        public Builder<K, V> put(K k, V v) {
            a(this.c + 1);
            b43.d(k, v);
            Object[] objArr = this.b;
            int i = this.c;
            objArr[i * 2] = k;
            objArr[(i * 2) + 1] = v;
            this.c = i + 1;
            return this;
        }

        public Builder<K, V> putAll(Iterable<? extends Map.Entry<? extends K, ? extends V>> iterable) {
            if (iterable instanceof Collection) {
                a(((Collection) iterable).size() + this.c);
            }
            Iterator<? extends Map.Entry<? extends K, ? extends V>> it = iterable.iterator();
            while (it.hasNext()) {
                put(it.next());
            }
            return this;
        }

        public Builder() {
            this(4);
        }

        public Builder<K, V> put(Map.Entry<? extends K, ? extends V> entry) {
            return put(entry.getKey(), entry.getValue());
        }

        public Builder<K, V> putAll(Map<? extends K, ? extends V> map) {
            return putAll(map.entrySet());
        }

        public ImmutableMap<K, V> build() {
            return buildOrThrow();
        }
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v, K k2, V v2) {
        b43.d(k, v);
        b43.d(k2, v2);
        return f.d(2, new Object[]{k, v, k2, v2}, null);
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v, K k2, V v2, K k3, V v3) {
        b43.d(k, v);
        b43.d(k2, v2);
        b43.d(k3, v3);
        return f.d(3, new Object[]{k, v, k2, v2, k3, v3}, null);
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v, K k2, V v2, K k3, V v3, K k4, V v4) {
        b43.d(k, v);
        b43.d(k2, v2);
        b43.d(k3, v3);
        b43.d(k4, v4);
        return f.d(4, new Object[]{k, v, k2, v2, k3, v3, k4, v4}, null);
    }

    public static <K, V> ImmutableMap<K, V> copyOf(Map<? extends K, ? extends V> map) {
        if ((map instanceof ImmutableMap) && !(map instanceof SortedMap)) {
            return (ImmutableMap) map;
        }
        return copyOf(map.entrySet());
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v, K k2, V v2, K k3, V v3, K k4, V v4, K k5, V v5) {
        b43.d(k, v);
        b43.d(k2, v2);
        b43.d(k3, v3);
        b43.d(k4, v4);
        b43.d(k5, v5);
        return f.d(5, new Object[]{k, v, k2, v2, k3, v3, k4, v4, k5, v5}, null);
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v, K k2, V v2, K k3, V v3, K k4, V v4, K k5, V v5, K k6, V v6) {
        b43.d(k, v);
        b43.d(k2, v2);
        b43.d(k3, v3);
        b43.d(k4, v4);
        b43.d(k5, v5);
        b43.d(k6, v6);
        return f.d(6, new Object[]{k, v, k2, v2, k3, v3, k4, v4, k5, v5, k6, v6}, null);
    }

    public static <T, K, V> Collector<T, ?, ImmutableMap<K, V>> toImmutableMap(Function<? super T, ? extends K> function, Function<? super T, ? extends V> function2, BinaryOperator<V> binaryOperator) {
        Collector collector = a.a;
        function.getClass();
        function2.getClass();
        binaryOperator.getClass();
        return Collectors.collectingAndThen(Collectors.toMap(function, function2, binaryOperator, new po((byte) 2)), new oo((byte) 4));
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v, K k2, V v2, K k3, V v3, K k4, V v4, K k5, V v5, K k6, V v6, K k7, V v7) {
        b43.d(k, v);
        b43.d(k2, v2);
        b43.d(k3, v3);
        b43.d(k4, v4);
        b43.d(k5, v5);
        b43.d(k6, v6);
        b43.d(k7, v7);
        return f.d(7, new Object[]{k, v, k2, v2, k3, v3, k4, v4, k5, v5, k6, v6, k7, v7}, null);
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v, K k2, V v2, K k3, V v3, K k4, V v4, K k5, V v5, K k6, V v6, K k7, V v7, K k8, V v8) {
        b43.d(k, v);
        b43.d(k2, v2);
        b43.d(k3, v3);
        b43.d(k4, v4);
        b43.d(k5, v5);
        b43.d(k6, v6);
        b43.d(k7, v7);
        b43.d(k8, v8);
        return f.d(8, new Object[]{k, v, k2, v2, k3, v3, k4, v4, k5, v5, k6, v6, k7, v7, k8, v8}, null);
    }

    public static <K, V> ImmutableMap<K, V> of(K k, V v, K k2, V v2, K k3, V v3, K k4, V v4, K k5, V v5, K k6, V v6, K k7, V v7, K k8, V v8, K k9, V v9) {
        b43.d(k, v);
        b43.d(k2, v2);
        b43.d(k3, v3);
        b43.d(k4, v4);
        b43.d(k5, v5);
        b43.d(k6, v6);
        b43.d(k7, v7);
        b43.d(k8, v8);
        b43.d(k9, v9);
        return f.d(9, new Object[]{k, v, k2, v2, k3, v3, k4, v4, k5, v5, k6, v6, k7, v7, k8, v8, k9, v9}, null);
    }

    public static <K, V> ImmutableMap<K, V> of() {
        return f.g;
    }
}
