package androidx.window.area;

import android.app.Activity;
import android.os.Binder;
import android.os.Build;
import android.util.Log;
import androidx.window.extensions.area.WindowAreaComponent;
import defpackage.bq1;
import defpackage.c50;
import defpackage.l80;
import defpackage.nh;
import defpackage.pa2;
import defpackage.pj1;
import defpackage.v40;
import java.util.List;
import java.util.concurrent.Executor;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class WindowAreaController {
    public static final Companion Companion = new Companion(0);
    public static final String a = pj1.a(WindowAreaController.class).getSimpleName();
    public static WindowAreaControllerDecorator b = v40.INSTANCE;

    public static final WindowAreaController getOrCreate() {
        return Companion.getOrCreate();
    }

    public static final void overrideDecorator(WindowAreaControllerDecorator windowAreaControllerDecorator) {
        Companion.overrideDecorator(windowAreaControllerDecorator);
    }

    public static final void reset() {
        Companion.reset();
    }

    public abstract Flow<List<WindowAreaInfo>> getWindowAreaInfos();

    public abstract void presentContentOnWindowArea(Binder binder, Activity activity, Executor executor, WindowAreaPresentationSessionCallback windowAreaPresentationSessionCallback);

    public abstract void transferActivityToWindowArea(Binder binder, Activity activity, Executor executor, WindowAreaSessionCallback windowAreaSessionCallback);

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        /* JADX WARN: Code duplicated, block: B:16:0x003f  */
        public final WindowAreaController getOrCreate() {
            WindowAreaController c50Var;
            WindowAreaComponent windowAreaComponentA = null;
            try {
                ClassLoader classLoader = Companion.class.getClassLoader();
                if (classLoader != null) {
                    windowAreaComponentA = new bq1(classLoader).a();
                }
            } catch (Throwable unused) {
                nh.INSTANCE.getClass();
                if (nh.a == pa2.LOG) {
                    Log.d(WindowAreaController.a, "Failed to load WindowExtensions");
                }
            }
            if (Build.VERSION.SDK_INT <= 29 || windowAreaComponentA == null) {
                c50Var = new c50();
            } else {
                l80.INSTANCE.getClass();
                if (l80.a() >= 3) {
                    c50Var = new a(windowAreaComponentA);
                } else {
                    c50Var = new c50();
                }
            }
            return WindowAreaController.b.a(c50Var);
        }

        public final void overrideDecorator(WindowAreaControllerDecorator windowAreaControllerDecorator) {
            windowAreaControllerDecorator.getClass();
            WindowAreaController.b = windowAreaControllerDecorator;
        }

        public final void reset() {
            WindowAreaController.b = v40.INSTANCE;
        }

        private Companion() {
        }
    }
}
