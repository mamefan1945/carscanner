package com.google.common.collect;

import defpackage.a92;
import defpackage.ah2;
import defpackage.kq0;
import defpackage.p5;
import defpackage.s21;
import java.util.Collection;
import java.util.Collections;
import java.util.Comparator;
import java.util.Iterator;
import java.util.NavigableSet;
import java.util.NoSuchElementException;
import java.util.Set;
import java.util.SortedSet;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h extends ImmutableSet implements NavigableSet, Iterable {
    public static final h f = new h(ImmutableList.of(), s21.b);
    public final transient Comparator c;
    public transient h d;
    public final transient ImmutableList e;

    public h(ImmutableList immutableList, Comparator comparator) {
        this.c = comparator;
        this.e = immutableList;
    }

    @Override // com.google.common.collect.ImmutableSet, com.google.common.collect.ImmutableCollection
    public final ImmutableList asList() {
        return this.e;
    }

    @Override // java.util.NavigableSet
    public final Object ceiling(Object obj) {
        int iN = n(obj, true);
        ImmutableList immutableList = this.e;
        if (iN == immutableList.size()) {
            return null;
        }
        return immutableList.get(iN);
    }

    @Override // java.util.SortedSet
    public final Comparator comparator() {
        return this.c;
    }

    @Override // com.google.common.collect.ImmutableCollection, java.util.AbstractCollection, java.util.Collection
    public final boolean contains(Object obj) {
        if (obj != null) {
            try {
                if (Collections.binarySearch(this.e, obj, this.c) >= 0) {
                    return true;
                }
            } catch (ClassCastException unused) {
            }
        }
        return false;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean containsAll(Collection collection) {
        Comparator comparator = this.c;
        if (!ah2.o(comparator, collection) || collection.size() <= 1) {
            return super.containsAll(collection);
        }
        a92 it = this.e.iterator();
        Iterator it2 = collection.iterator();
        if (!it.hasNext()) {
            return false;
        }
        Object next = it2.next();
        Object next2 = it.next();
        while (true) {
            try {
                int iCompare = comparator.compare(next2, next);
                if (iCompare < 0) {
                    if (!it.hasNext()) {
                        return false;
                    }
                    next2 = it.next();
                } else if (iCompare == 0) {
                    if (!it2.hasNext()) {
                        return true;
                    }
                    next = it2.next();
                } else if (iCompare > 0) {
                    return false;
                }
            } catch (ClassCastException | NullPointerException unused) {
                return false;
            }
        }
    }

    @Override // com.google.common.collect.ImmutableCollection
    public final int d(int i, Object[] objArr) {
        return this.e.d(i, objArr);
    }

    @Override // java.util.NavigableSet
    public final Iterator descendingIterator() {
        return this.e.reverse().iterator();
    }

    @Override // java.util.NavigableSet
    public final NavigableSet descendingSet() {
        h hVar;
        h hVar2 = this.d;
        if (hVar2 != null) {
            return hVar2;
        }
        Comparator comparatorReverseOrder = Collections.reverseOrder(this.c);
        if (isEmpty()) {
            hVar = s21.b != comparatorReverseOrder ? new h(ImmutableList.of(), comparatorReverseOrder) : f;
        } else {
            hVar = new h(this.e.reverse(), comparatorReverseOrder);
        }
        this.d = hVar;
        hVar.d = this;
        return hVar;
    }

    @Override // com.google.common.collect.ImmutableCollection
    public final Object[] e() {
        return this.e.e();
    }

    @Override // com.google.common.collect.ImmutableSet, java.util.Collection, java.util.Set
    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof Set)) {
            return false;
        }
        Set set = (Set) obj;
        ImmutableList immutableList = this.e;
        if (immutableList.size() != set.size()) {
            return false;
        }
        if (isEmpty()) {
            return true;
        }
        Comparator comparator = this.c;
        if (!ah2.o(comparator, set)) {
            return containsAll(set);
        }
        Iterator it = set.iterator();
        try {
            a92 it2 = immutableList.iterator();
            while (it2.hasNext()) {
                Object next = it2.next();
                Object next2 = it.next();
                if (next2 == null || comparator.compare(next, next2) != 0) {
                    return false;
                }
            }
            return true;
        } catch (ClassCastException | NoSuchElementException unused) {
            return false;
        }
    }

    @Override // com.google.common.collect.ImmutableCollection
    public final int f() {
        return this.e.f();
    }

    @Override // java.util.SortedSet
    public final Object first() {
        if (!isEmpty()) {
            return this.e.get(0);
        }
        kq0.p();
        return null;
    }

    @Override // java.util.NavigableSet
    public final Object floor(Object obj) {
        int iM = m(obj, true) - 1;
        if (iM == -1) {
            return null;
        }
        return this.e.get(iM);
    }

    @Override // com.google.common.collect.ImmutableCollection
    public final int g() {
        return this.e.g();
    }

    @Override // com.google.common.collect.ImmutableCollection
    public final boolean h() {
        return this.e.h();
    }

    @Override // java.util.NavigableSet
    public final NavigableSet headSet(Object obj, boolean z) {
        obj.getClass();
        return l(0, m(obj, z));
    }

    @Override // java.util.NavigableSet
    public final Object higher(Object obj) {
        int iN = n(obj, false);
        ImmutableList immutableList = this.e;
        if (iN == immutableList.size()) {
            return null;
        }
        return immutableList.get(iN);
    }

    @Override // com.google.common.collect.ImmutableSet, com.google.common.collect.ImmutableCollection, java.util.AbstractCollection, java.util.Collection, java.lang.Iterable
    public final a92 iterator() {
        return this.e.iterator();
    }

    public final h l(int i, int i2) {
        ImmutableList immutableList = this.e;
        if (i == 0 && i2 == immutableList.size()) {
            return this;
        }
        Comparator comparator = this.c;
        if (i < i2) {
            return new h(immutableList.subList(i, i2), comparator);
        }
        return s21.b != comparator ? new h(ImmutableList.of(), comparator) : f;
    }

    @Override // java.util.SortedSet
    public final Object last() {
        if (isEmpty()) {
            kq0.p();
            return null;
        }
        ImmutableList immutableList = this.e;
        return immutableList.get(immutableList.size() - 1);
    }

    @Override // java.util.NavigableSet
    public final Object lower(Object obj) {
        int iM = m(obj, false) - 1;
        if (iM == -1) {
            return null;
        }
        return this.e.get(iM);
    }

    public final int m(Object obj, boolean z) {
        obj.getClass();
        int iBinarySearch = Collections.binarySearch(this.e, obj, this.c);
        if (iBinarySearch >= 0) {
            return z ? iBinarySearch + 1 : iBinarySearch;
        }
        return ~iBinarySearch;
    }

    public final int n(Object obj, boolean z) {
        obj.getClass();
        int iBinarySearch = Collections.binarySearch(this.e, obj, this.c);
        if (iBinarySearch >= 0) {
            return z ? iBinarySearch : iBinarySearch + 1;
        }
        return ~iBinarySearch;
    }

    @Override // java.util.NavigableSet
    public final Object pollFirst() {
        throw new UnsupportedOperationException();
    }

    @Override // java.util.NavigableSet
    public final Object pollLast() {
        throw new UnsupportedOperationException();
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final int size() {
        return this.e.size();
    }

    @Override // java.util.NavigableSet, java.util.SortedSet
    public final SortedSet subSet(Object obj, Object obj2) {
        obj.getClass();
        obj2.getClass();
        if (this.c.compare(obj, obj2) <= 0) {
            h hVarL = l(n(obj, true), this.e.size());
            return hVarL.l(0, hVarL.m(obj2, false));
        }
        p5.g();
        return null;
    }

    @Override // java.util.NavigableSet, java.util.SortedSet
    public final SortedSet tailSet(Object obj) {
        obj.getClass();
        return l(n(obj, true), this.e.size());
    }

    @Override // com.google.common.collect.ImmutableSet, com.google.common.collect.ImmutableCollection, java.util.AbstractCollection, java.util.Collection, java.lang.Iterable
    public final Iterator iterator() {
        return this.e.iterator();
    }

    @Override // java.util.NavigableSet, java.util.SortedSet
    public final SortedSet headSet(Object obj) {
        obj.getClass();
        return l(0, m(obj, false));
    }

    @Override // java.util.NavigableSet
    public final NavigableSet tailSet(Object obj, boolean z) {
        obj.getClass();
        return l(n(obj, z), this.e.size());
    }

    @Override // java.util.NavigableSet
    public final NavigableSet subSet(Object obj, boolean z, Object obj2, boolean z2) {
        obj.getClass();
        obj2.getClass();
        if (this.c.compare(obj, obj2) <= 0) {
            h hVarL = l(n(obj, z), this.e.size());
            return hVarL.l(0, hVarL.m(obj2, z2));
        }
        p5.g();
        return null;
    }
}
