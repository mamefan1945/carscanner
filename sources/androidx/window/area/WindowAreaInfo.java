package androidx.window.area;

import android.os.Binder;
import androidx.window.extensions.area.ExtensionWindowAreaPresentation;
import androidx.window.extensions.area.WindowAreaComponent;
import androidx.window.layout.WindowMetrics;
import defpackage.dj1;
import defpackage.im0;
import defpackage.jj1;
import defpackage.l80;
import defpackage.my1;
import defpackage.qc;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WindowAreaInfo {
    public WindowMetrics a;
    public final Type b;
    public final Binder c;
    public final WindowAreaComponent d;
    public final HashMap e;

    public WindowAreaInfo(WindowMetrics windowMetrics, Type type, Binder binder, WindowAreaComponent windowAreaComponent) {
        type.getClass();
        windowAreaComponent.getClass();
        this.a = windowMetrics;
        this.b = type;
        this.c = binder;
        this.d = windowAreaComponent;
        this.e = new HashMap();
    }

    public final WindowAreaSession a(WindowAreaCapability.Operation operation) {
        if (operation == WindowAreaCapability.Operation.OPERATION_TRANSFER_ACTIVITY_TO_AREA) {
            return new qc(this.d);
        }
        if (operation != WindowAreaCapability.Operation.OPERATION_PRESENT_ON_AREA) {
            jj1.h("Invalid operation provided");
            return null;
        }
        WindowAreaComponent windowAreaComponent = this.d;
        ExtensionWindowAreaPresentation rearDisplayPresentation = windowAreaComponent.getRearDisplayPresentation();
        rearDisplayPresentation.getClass();
        l80.INSTANCE.getClass();
        return new dj1(windowAreaComponent, rearDisplayPresentation, l80.a());
    }

    public final boolean equals(Object obj) {
        if (!(obj instanceof WindowAreaInfo)) {
            return false;
        }
        WindowAreaInfo windowAreaInfo = (WindowAreaInfo) obj;
        return this.a.equals(windowAreaInfo.a) && im0.c(this.b, windowAreaInfo.b) && im0.c(this.e.entrySet(), windowAreaInfo.e.entrySet());
    }

    public final WindowAreaSession getActiveSession(WindowAreaCapability.Operation operation) {
        operation.getClass();
        if (!im0.c(getCapability(operation).getStatus(), WindowAreaCapability.Status.WINDOW_AREA_STATUS_ACTIVE)) {
            my1.k("No session is currently active");
            return null;
        }
        if (im0.c(this.b, Type.TYPE_REAR_FACING)) {
            return a(operation);
        }
        return null;
    }

    public final WindowAreaCapability getCapability(WindowAreaCapability.Operation operation) {
        operation.getClass();
        WindowAreaCapability windowAreaCapability = (WindowAreaCapability) this.e.get(operation);
        return windowAreaCapability == null ? new WindowAreaCapability(operation, WindowAreaCapability.Status.WINDOW_AREA_STATUS_UNSUPPORTED) : windowAreaCapability;
    }

    public final WindowMetrics getMetrics() {
        return this.a;
    }

    public final Binder getToken() {
        return this.c;
    }

    public final Type getType() {
        return this.b;
    }

    public final int hashCode() {
        return this.e.entrySet().hashCode() + ((this.b.hashCode() + (this.a.hashCode() * 31)) * 31);
    }

    public final void setMetrics(WindowMetrics windowMetrics) {
        windowMetrics.getClass();
        this.a = windowMetrics;
    }

    public final String toString() {
        return "WindowAreaInfo{ Metrics: " + this.a + ", type: " + this.b + ", Capabilities: " + this.e.entrySet() + " }";
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Type {
        public static final Companion Companion = new Companion(0);
        public static final Type TYPE_REAR_FACING = new Type();

        public final String toString() {
            return "REAR FACING";
        }

        /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
        public static final class Companion {
            public /* synthetic */ Companion(int i) {
                this();
            }

            private Companion() {
            }
        }
    }
}
