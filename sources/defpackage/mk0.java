package defpackage;

import com.google.common.collect.ImmutableList;
import java.util.Iterator;
import java.util.ListIterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mk0 extends ImmutableList {
    public final transient ImmutableList c;

    public mk0(ImmutableList immutableList) {
        this.c = immutableList;
    }

    @Override // com.google.common.collect.ImmutableList, com.google.common.collect.ImmutableCollection, java.util.AbstractCollection, java.util.Collection
    public final boolean contains(Object obj) {
        return this.c.contains(obj);
    }

    @Override // java.util.List
    public final Object get(int i) {
        ImmutableList immutableList = this.c;
        y23.e(i, immutableList.size());
        return immutableList.get((immutableList.size() - 1) - i);
    }

    @Override // com.google.common.collect.ImmutableCollection
    public final boolean h() {
        return this.c.h();
    }

    @Override // com.google.common.collect.ImmutableList, java.util.List
    public final int indexOf(Object obj) {
        ImmutableList immutableList = this.c;
        int iLastIndexOf = immutableList.lastIndexOf(obj);
        if (iLastIndexOf >= 0) {
            return (immutableList.size() - 1) - iLastIndexOf;
        }
        return -1;
    }

    @Override // com.google.common.collect.ImmutableList, com.google.common.collect.ImmutableCollection, java.util.AbstractCollection, java.util.Collection, java.lang.Iterable
    public final /* bridge */ /* synthetic */ Iterator iterator() {
        return super.iterator();
    }

    @Override // com.google.common.collect.ImmutableList, java.util.List
    public final int lastIndexOf(Object obj) {
        ImmutableList immutableList = this.c;
        int iIndexOf = immutableList.indexOf(obj);
        if (iIndexOf >= 0) {
            return (immutableList.size() - 1) - iIndexOf;
        }
        return -1;
    }

    @Override // com.google.common.collect.ImmutableList, java.util.List
    public final /* bridge */ /* synthetic */ ListIterator listIterator() {
        return super.listIterator();
    }

    @Override // com.google.common.collect.ImmutableList
    public final ImmutableList reverse() {
        return this.c;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.c.size();
    }

    @Override // com.google.common.collect.ImmutableList, java.util.List
    public final ImmutableList subList(int i, int i2) {
        ImmutableList immutableList = this.c;
        y23.g(i, i2, immutableList.size());
        return immutableList.subList(immutableList.size() - i2, immutableList.size() - i).reverse();
    }

    @Override // com.google.common.collect.ImmutableList, java.util.List
    public final /* bridge */ /* synthetic */ ListIterator listIterator(int i) {
        return super.listIterator(i);
    }
}
