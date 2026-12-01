package androidx.window.embedding;

import android.app.Activity;
import android.content.Context;
import android.os.Bundle;
import defpackage.r2;
import defpackage.wa;
import defpackage.x70;
import java.util.Set;
import java.util.concurrent.locks.ReentrantLock;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface EmbeddingBackend {
    public static final Companion Companion = Companion.a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public static final /* synthetic */ Companion a = new Companion();
        public static Function1 b = e.INSTANCE;

        private Companion() {
        }

        public final EmbeddingBackend getInstance(Context context) {
            context.getClass();
            Function1 function1 = b;
            n.Companion.getClass();
            if (n.g == null) {
                ReentrantLock reentrantLock = n.h;
                reentrantLock.lock();
                try {
                    if (n.g == null) {
                        Context applicationContext = context.getApplicationContext();
                        applicationContext.getClass();
                        n.g = new n(applicationContext, x70.a(applicationContext));
                    }
                    reentrantLock.unlock();
                } catch (Throwable th) {
                    reentrantLock.unlock();
                    throw th;
                }
            }
            n nVar = n.g;
            nVar.getClass();
            return (EmbeddingBackend) function1.invoke(nVar);
        }

        public final void overrideDecorator(EmbeddingBackendDecorator embeddingBackendDecorator) {
            embeddingBackendDecorator.getClass();
            b = new f(1, embeddingBackendDecorator, EmbeddingBackendDecorator.class, "decorate", "decorate(Landroidx/window/embedding/EmbeddingBackend;)Landroidx/window/embedding/EmbeddingBackend;", 0);
        }

        public final void reset() {
            b = g.INSTANCE;
        }
    }

    void a(String str, wa waVar, r2 r2Var);

    void b(String str, OverlayAttributes overlayAttributes);

    void c(r2 r2Var);

    void d(Function1 function1);

    void e(Set set);

    void f(Activity activity, wa waVar, r2 r2Var);

    void g(r2 r2Var);

    boolean h(Activity activity);

    Bundle i(Bundle bundle, OverlayCreateParams overlayCreateParams);

    void j(EmbeddingRule embeddingRule);

    void k(int i);

    Set l();

    void m(Set set);

    void n(SplitInfo splitInfo, SplitAttributes splitAttributes);

    void o();

    void p();

    void q(Activity activity, r2 r2Var);

    Bundle r(Bundle bundle, ActivityStack activityStack);

    void s(EmbeddingRule embeddingRule);

    boolean t(int i, SplitPinRule splitPinRule);

    void u(Function1 function1);

    SplitController.SplitSupportStatus v();

    void w(EmbeddingConfiguration embeddingConfiguration);

    ActivityStack x(Activity activity);

    void y(r2 r2Var);

    void z();
}
