package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uw2 extends hx2 {
    public final transient int c;
    public final transient int d;
    public final /* synthetic */ hx2 e;

    public uw2(hx2 hx2Var, int i, int i2) {
        this.e = hx2Var;
        this.c = i;
        this.d = i2;
    }

    @Override // defpackage.zv2
    public final int e() {
        return this.e.f() + this.c + this.d;
    }

    @Override // defpackage.zv2
    public final int f() {
        return this.e.f() + this.c;
    }

    @Override // java.util.List
    public final Object get(int i) {
        wm3.n(i, this.d);
        return this.e.get(i + this.c);
    }

    @Override // defpackage.zv2
    public final boolean h() {
        return true;
    }

    @Override // defpackage.zv2
    public final Object[] i() {
        return this.e.i();
    }

    @Override // defpackage.hx2, java.util.List
    /* JADX INFO: renamed from: j, reason: merged with bridge method [inline-methods] */
    public final hx2 subList(int i, int i2) {
        wm3.s(i, i2, this.d);
        int i3 = this.c;
        return this.e.subList(i + i3, i2 + i3);
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.d;
    }
}
