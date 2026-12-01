package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yv2 extends zn2 {
    public final Object b;
    public boolean c;

    public yv2(Object obj) {
        super((byte) 1);
        this.b = obj;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        return !this.c;
    }

    @Override // java.util.Iterator
    public final Object next() {
        if (this.c) {
            kq0.p();
            return null;
        }
        this.c = true;
        return this.b;
    }
}
