package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xl3 implements yl3 {
    public static final Object c = new Object();
    public volatile yl3 a;
    public volatile Object b;

    public static xl3 a(yl3 yl3Var) {
        if (yl3Var instanceof xl3) {
            return (xl3) yl3Var;
        }
        xl3 xl3Var = new xl3();
        xl3Var.b = c;
        xl3Var.a = yl3Var;
        return xl3Var;
    }

    @Override // defpackage.yl3
    public final Object zzb() {
        Object obj = this.b;
        Object obj2 = c;
        if (obj != obj2) {
            return obj;
        }
        synchronized (this) {
            try {
                Object obj3 = this.b;
                if (obj3 != obj2) {
                    return obj3;
                }
                Object objZzb = this.a.zzb();
                Object obj4 = this.b;
                if (obj4 != obj2 && obj4 != objZzb) {
                    throw new IllegalStateException("Scoped provider was invoked recursively returning different results: " + obj4 + " & " + objZzb + ". This is likely due to a circular dependency.");
                }
                this.b = objZzb;
                this.a = null;
                return objZzb;
            } catch (Throwable th) {
                throw th;
            }
        }
    }
}
