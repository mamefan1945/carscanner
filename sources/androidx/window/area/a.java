package androidx.window.area;

import android.app.Activity;
import android.os.Binder;
import android.util.DisplayMetrics;
import android.util.Log;
import androidx.window.extensions.area.ExtensionWindowAreaStatus;
import androidx.window.extensions.area.WindowAreaComponent;
import androidx.window.layout.WindowMetrics;
import androidx.window.layout.WindowMetricsCalculator;
import defpackage.im0;
import defpackage.jb1;
import defpackage.je2;
import defpackage.k2;
import defpackage.ne2;
import defpackage.oh;
import defpackage.pe2;
import defpackage.pj1;
import defpackage.pt;
import defpackage.re2;
import defpackage.se2;
import defpackage.ug;
import defpackage.ve2;
import defpackage.wm3;
import defpackage.y23;
import java.util.HashMap;
import java.util.concurrent.Executor;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends WindowAreaController {
    public static final ne2 Companion = new ne2();
    public static final String i = pj1.a(a.class).getSimpleName();
    public final WindowAreaComponent c;
    public WindowAreaCapability.Status d;
    public WindowAreaCapability.Status e;
    public boolean f;
    public boolean g;
    public final HashMap h;

    public a(WindowAreaComponent windowAreaComponent) {
        this.c = windowAreaComponent;
        WindowAreaCapability.Status.Companion.getClass();
        WindowAreaCapability.Status status = WindowAreaCapability.Status.b;
        this.d = status;
        this.e = status;
        this.h = new HashMap();
    }

    public final void a(Activity activity, Executor executor, WindowAreaSessionCallback windowAreaSessionCallback) {
        if (im0.c(this.d, WindowAreaCapability.Status.WINDOW_AREA_STATUS_ACTIVE)) {
            new IllegalStateException("The WindowArea feature is currently active, WindowAreaInfo#getActiveSessioncan be used to get an instance of the current active session");
            windowAreaSessionCallback.b();
        } else if (!im0.c(this.d, WindowAreaCapability.Status.WINDOW_AREA_STATUS_AVAILABLE)) {
            new IllegalStateException("The WindowArea feature is currently not available to be entered");
            windowAreaSessionCallback.b();
        } else {
            this.f = true;
            this.c.startRearDisplaySession(activity, new re2(this, executor, windowAreaSessionCallback, this.c));
        }
    }

    public final void b(Activity activity, Executor executor, WindowAreaPresentationSessionCallback windowAreaPresentationSessionCallback) {
        if (im0.c(this.e, WindowAreaCapability.Status.WINDOW_AREA_STATUS_AVAILABLE)) {
            this.g = true;
            this.c.startRearDisplayPresentationSession(activity, new pe2(this, executor, windowAreaPresentationSessionCallback, this.c));
        } else {
            new IllegalStateException("The WindowArea feature is currently not available to be entered");
            windowAreaPresentationSessionCallback.b();
        }
    }

    public final void c(int i2) {
        WindowMetricsCalculator.Companion companion = WindowMetricsCalculator.Companion;
        DisplayMetrics rearDisplayMetrics = this.c.getRearDisplayMetrics();
        rearDisplayMetrics.getClass();
        companion.getClass();
        WindowMetrics windowMetrics = new WindowMetrics(new ug(0, 0, rearDisplayMetrics.widthPixels, rearDisplayMetrics.heightPixels), rearDisplayMetrics.density);
        WindowAreaCapability.Status statusA = je2.a(je2.INSTANCE, i2, this.f);
        this.d = statusA;
        e(WindowAreaCapability.Operation.OPERATION_TRANSFER_ACTIVITY_TO_AREA, statusA, windowMetrics);
    }

    public final void d(ExtensionWindowAreaStatus extensionWindowAreaStatus) {
        this.e = je2.a(je2.INSTANCE, extensionWindowAreaStatus.getWindowAreaStatus(), this.g);
        WindowMetricsCalculator.Companion companion = WindowMetricsCalculator.Companion;
        DisplayMetrics windowAreaDisplayMetrics = extensionWindowAreaStatus.getWindowAreaDisplayMetrics();
        windowAreaDisplayMetrics.getClass();
        companion.getClass();
        e(WindowAreaCapability.Operation.OPERATION_PRESENT_ON_AREA, this.e, new WindowMetrics(new ug(0, 0, windowAreaDisplayMetrics.widthPixels, windowAreaDisplayMetrics.heightPixels), windowAreaDisplayMetrics.density));
    }

    public final void e(WindowAreaCapability.Operation operation, WindowAreaCapability.Status status, WindowMetrics windowMetrics) {
        HashMap map = this.h;
        WindowAreaInfo windowAreaInfo = (WindowAreaInfo) map.get("WINDOW_AREA_REAR_DISPLAY");
        if (!im0.c(status, WindowAreaCapability.Status.WINDOW_AREA_STATUS_UNSUPPORTED)) {
            if (windowAreaInfo == null) {
                windowAreaInfo = new WindowAreaInfo(windowMetrics, WindowAreaInfo.Type.TYPE_REAR_FACING, jb1.g(), this.c);
            }
            windowAreaInfo.e.put(operation, new WindowAreaCapability(operation, status));
            windowAreaInfo.setMetrics(windowMetrics);
            map.put("WINDOW_AREA_REAR_DISPLAY", windowAreaInfo);
            return;
        }
        if (windowAreaInfo != null) {
            HashMap map2 = windowAreaInfo.e;
            for (Object obj : map2.values()) {
                obj.getClass();
                if (!im0.c(((WindowAreaCapability) obj).getStatus(), WindowAreaCapability.Status.WINDOW_AREA_STATUS_UNSUPPORTED)) {
                    map2.put(operation, new WindowAreaCapability(operation, status));
                    return;
                }
            }
            map.remove("WINDOW_AREA_REAR_DISPLAY");
        }
    }

    @Override // androidx.window.area.WindowAreaController
    public final Flow getWindowAreaInfos() {
        return wm3.b(new ve2(this, null));
    }

    @Override // androidx.window.area.WindowAreaController
    public final void presentContentOnWindowArea(Binder binder, Activity activity, Executor executor, WindowAreaPresentationSessionCallback windowAreaPresentationSessionCallback) {
        binder.getClass();
        activity.getClass();
        executor.getClass();
        windowAreaPresentationSessionCallback.getClass();
        if (!im0.c(binder.getInterfaceDescriptor(), "WINDOW_AREA_REAR_DISPLAY")) {
            executor.execute(new k2(windowAreaPresentationSessionCallback, (byte) 25));
            return;
        }
        WindowAreaCapability.Status status = this.e;
        WindowAreaCapability.Status.Companion.getClass();
        if (!im0.c(status, WindowAreaCapability.Status.b)) {
            b(activity, executor, windowAreaPresentationSessionCallback);
        } else {
            Log.d(i, "Force updating currentRearDisplayPresentationStatus");
            oh.a(pt.a(y23.k(executor)), null, null, new se2(this, activity, executor, windowAreaPresentationSessionCallback, null, (byte) 0), 3);
        }
    }

    @Override // androidx.window.area.WindowAreaController
    public final void transferActivityToWindowArea(Binder binder, Activity activity, Executor executor, WindowAreaSessionCallback windowAreaSessionCallback) {
        binder.getClass();
        activity.getClass();
        executor.getClass();
        windowAreaSessionCallback.getClass();
        if (!im0.c(binder.getInterfaceDescriptor(), "WINDOW_AREA_REAR_DISPLAY")) {
            executor.execute(new k2(windowAreaSessionCallback, (byte) 26));
            return;
        }
        WindowAreaCapability.Status status = this.d;
        WindowAreaCapability.Status.Companion.getClass();
        if (!im0.c(status, WindowAreaCapability.Status.b)) {
            a(activity, executor, windowAreaSessionCallback);
        } else {
            Log.d(i, "Force updating currentRearDisplayModeStatus");
            oh.a(pt.a(y23.k(executor)), null, null, new se2(this, activity, executor, windowAreaSessionCallback, null, (byte) 1), 3);
        }
    }
}
