package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class b02 extends ss implements nf0 {
    public final byte d;

    /* JADX WARN: Multi-variable type inference failed */
    public b02(int i, Continuation continuation) {
        super(continuation);
        this.d = i;
    }

    @Override // defpackage.nf0
    public final int a() {
        return this.d;
    }

    @Override // defpackage.je
    public final String toString() {
        if (this.a != null) {
            return super.toString();
        }
        pj1.a.getClass();
        return uj1.a(this);
    }
}
