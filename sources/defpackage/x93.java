package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x93 extends z93 {
    public final transient int c;
    public final transient int d;
    public final /* synthetic */ z93 e;

    public x93(z93 z93Var, int i, int i2) {
        this.e = z93Var;
        this.c = i;
        this.d = i2;
    }

    @Override // defpackage.q93
    public final Object[] d() {
        return this.e.d();
    }

    @Override // defpackage.q93
    public final int e() {
        return this.e.e() + this.c;
    }

    @Override // defpackage.q93
    public final int f() {
        return this.e.e() + this.c + this.d;
    }

    @Override // java.util.List
    public final Object get(int i) {
        ah2.G(i, this.d);
        return this.e.get(i + this.c);
    }

    @Override // defpackage.z93, java.util.List
    /* JADX INFO: renamed from: i */
    public final z93 subList(int i, int i2) {
        ah2.H(i, i2, this.d);
        int i3 = this.c;
        return this.e.subList(i + i3, i2 + i3);
    }

    @Override // java.util.AbstractCollection, java.util.Collection, java.util.List
    public final int size() {
        return this.d;
    }
}
