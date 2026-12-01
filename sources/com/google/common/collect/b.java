package com.google.common.collect;

import defpackage.b43;
import defpackage.im0;
import java.util.Arrays;
import java.util.Collection;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class b extends ImmutableCollection.Builder {
    public Object[] a;
    public int b;
    public boolean c;

    public b(int i) {
        b43.e(i, "initialCapacity");
        this.a = new Object[i];
        this.b = 0;
    }

    @Override // com.google.common.collect.ImmutableCollection.Builder
    public b add(Object obj) {
        obj.getClass();
        b(1);
        Object[] objArr = this.a;
        int i = this.b;
        this.b = i + 1;
        objArr[i] = obj;
        return this;
    }

    @Override // com.google.common.collect.ImmutableCollection.Builder
    public ImmutableCollection.Builder addAll(Iterable iterable) {
        if (iterable instanceof Collection) {
            Collection collection = (Collection) iterable;
            b(collection.size());
            if (collection instanceof ImmutableCollection) {
                this.b = ((ImmutableCollection) collection).d(this.b, this.a);
                return this;
            }
        }
        super.addAll(iterable);
        return this;
    }

    public final void b(int i) {
        Object[] objArr = this.a;
        int iA = ImmutableCollection.Builder.a(objArr.length, this.b + i);
        if (iA > objArr.length || this.c) {
            this.a = Arrays.copyOf(this.a, iA);
            this.c = false;
        }
    }

    public final void addAll(Object[] objArr, int i) {
        im0.g(i, objArr);
        b(i);
        System.arraycopy(objArr, 0, this.a, this.b, i);
        this.b += i;
    }
}
