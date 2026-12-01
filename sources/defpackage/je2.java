package defpackage;

import androidx.window.area.WindowAreaCapability;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class je2 {
    public static final je2 INSTANCE = new je2();

    public static WindowAreaCapability.Status a(je2 je2Var, int i, boolean z) {
        l80.INSTANCE.getClass();
        int iA = l80.a();
        je2Var.getClass();
        if (iA <= 3) {
            ke2.INSTANCE.getClass();
            if (i == 0) {
                return WindowAreaCapability.Status.WINDOW_AREA_STATUS_UNSUPPORTED;
            }
            if (i == 1) {
                return z ? WindowAreaCapability.Status.WINDOW_AREA_STATUS_ACTIVE : WindowAreaCapability.Status.WINDOW_AREA_STATUS_UNAVAILABLE;
            }
            if (i != 2) {
                return i != 3 ? WindowAreaCapability.Status.WINDOW_AREA_STATUS_UNSUPPORTED : WindowAreaCapability.Status.WINDOW_AREA_STATUS_ACTIVE;
            }
            return WindowAreaCapability.Status.WINDOW_AREA_STATUS_AVAILABLE;
        }
        le2.INSTANCE.getClass();
        if (i == 0) {
            return WindowAreaCapability.Status.WINDOW_AREA_STATUS_UNSUPPORTED;
        }
        if (i == 1) {
            return WindowAreaCapability.Status.WINDOW_AREA_STATUS_UNAVAILABLE;
        }
        if (i != 2) {
            return i != 3 ? WindowAreaCapability.Status.WINDOW_AREA_STATUS_UNSUPPORTED : WindowAreaCapability.Status.WINDOW_AREA_STATUS_ACTIVE;
        }
        return WindowAreaCapability.Status.WINDOW_AREA_STATUS_AVAILABLE;
    }
}
