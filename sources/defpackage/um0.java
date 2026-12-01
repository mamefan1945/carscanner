package defpackage;

import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class um0 extends jn0 {
    public final Function1 d;

    public um0(Function1 function1) {
        this.d = function1;
    }

    @Override // defpackage.jn0
    public final boolean m() {
        return false;
    }

    @Override // defpackage.jn0
    public final void n(Throwable th) {
        this.d.invoke(th);
    }
}
