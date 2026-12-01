package defpackage;

import java.util.concurrent.CancellationException;
import kotlin.coroutines.g;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public interface fn0 extends g {
    public static final en0 Key = en0.a;

    boolean a();

    void c(CancellationException cancellationException);

    b00 i(uh2 uh2Var);

    boolean isCancelled();

    b00 l(boolean z, boolean z2, qm0 qm0Var);

    yl m(pn0 pn0Var);

    CancellationException q();

    boolean start();
}
