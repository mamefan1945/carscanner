package androidx.window.layout;

import android.app.Activity;
import android.content.Context;
import androidx.window.WindowSdkExtensions;
import defpackage.ag2;
import defpackage.bv1;
import defpackage.dv1;
import defpackage.gv1;
import defpackage.j02;
import defpackage.k11;
import defpackage.nr2;
import defpackage.pj1;
import defpackage.ra2;
import defpackage.u40;
import defpackage.we2;
import java.math.BigInteger;
import java.util.concurrent.locks.ReentrantLock;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface WindowInfoTracker {
    public static final Companion Companion = Companion.a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public static final /* synthetic */ Companion a = new Companion();
        public static final j02 b;
        public static WindowInfoTrackerDecorator c;

        static {
            pj1.a(WindowInfoTracker.class).getSimpleName();
            b = nr2.g(b.INSTANCE);
            c = u40.INSTANCE;
        }

        private Companion() {
        }

        public final WindowInfoTracker getOrCreate(Context context) {
            context.getClass();
            we2 we2Var = (we2) b.getValue();
            if (we2Var == null) {
                gv1.Companion.getClass();
                if (gv1.c == null) {
                    ReentrantLock reentrantLock = gv1.d;
                    reentrantLock.lock();
                    try {
                        if (gv1.c == null) {
                            dv1 dv1Var = null;
                            try {
                                dv1.Companion.getClass();
                                ra2 ra2VarC = bv1.c();
                                if (ra2VarC != null) {
                                    ra2.Companion.getClass();
                                    ra2 ra2Var = ra2.f;
                                    ra2Var.getClass();
                                    Object value = ra2VarC.e.getValue();
                                    value.getClass();
                                    Object value2 = ra2Var.e.getValue();
                                    value2.getClass();
                                    if (((BigInteger) value).compareTo((BigInteger) value2) >= 0) {
                                        dv1 dv1Var2 = new dv1(context);
                                        if (dv1Var2.e()) {
                                            dv1Var = dv1Var2;
                                        }
                                    }
                                }
                            } catch (Throwable unused) {
                            }
                            gv1.c = new gv1(dv1Var);
                        }
                        reentrantLock.unlock();
                    } catch (Throwable th) {
                        reentrantLock.unlock();
                        throw th;
                    }
                }
                we2Var = gv1.c;
                we2Var.getClass();
            }
            return c.a(new k11(new ag2(), we2Var, WindowSdkExtensions.Companion.getInstance()));
        }

        public final void overrideDecorator(WindowInfoTrackerDecorator windowInfoTrackerDecorator) {
            windowInfoTrackerDecorator.getClass();
            c = windowInfoTrackerDecorator;
        }

        public final void reset() {
            c = u40.INSTANCE;
        }
    }

    Flow a(Activity activity);
}
