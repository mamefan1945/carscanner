package defpackage;

import java.util.concurrent.CancellationException;
import kotlin.coroutines.a;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class z61 extends a implements fn0 {
    public static final z61 INSTANCE = new z61(fn0.Key);

    @Override // defpackage.fn0
    public final boolean a() {
        return true;
    }

    @Override // defpackage.fn0
    public final b00 i(uh2 uh2Var) {
        return a71.INSTANCE;
    }

    @Override // defpackage.fn0
    public final boolean isCancelled() {
        return false;
    }

    @Override // defpackage.fn0
    public final b00 l(boolean z, boolean z2, qm0 qm0Var) {
        return a71.INSTANCE;
    }

    @Override // defpackage.fn0
    public final yl m(pn0 pn0Var) {
        return a71.INSTANCE;
    }

    @Override // defpackage.fn0
    public final CancellationException q() {
        throw new IllegalStateException("This job is always active");
    }

    @Override // defpackage.fn0
    public final boolean start() {
        return false;
    }

    public final String toString() {
        return "NonCancellable";
    }

    @Override // defpackage.fn0, defpackage.el
    public final void c(CancellationException cancellationException) {
    }
}
