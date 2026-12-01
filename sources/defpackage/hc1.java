package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hc1 extends gc1 {
    public final Object d;

    public hc1(int i) {
        super(i);
        this.d = new Object();
    }

    @Override // defpackage.gc1, defpackage.fc1
    public final boolean a(Object obj) {
        boolean zA;
        obj.getClass();
        synchronized (this.d) {
            zA = super.a(obj);
        }
        return zA;
    }

    @Override // defpackage.gc1, defpackage.fc1
    public final Object b() {
        Object objB;
        synchronized (this.d) {
            objB = super.b();
        }
        return objB;
    }
}
