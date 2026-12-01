package defpackage;

import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g03 extends ty2 {
    public final transient n03 c;
    public final transient k03 d;

    public g03(n03 n03Var, k03 k03Var) {
        this.c = n03Var;
        this.d = k03Var;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final boolean contains(Object obj) {
        return this.c.get(obj) != null;
    }

    @Override // defpackage.zv2
    public final int d(Object[] objArr) {
        return this.d.d(objArr);
    }

    @Override // defpackage.ty2, defpackage.zv2
    public final hx2 g() {
        return this.d;
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.lang.Iterable, java.util.Set
    public final /* synthetic */ Iterator iterator() {
        return this.d.listIterator(0);
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.Set
    public final int size() {
        return this.c.f;
    }
}
