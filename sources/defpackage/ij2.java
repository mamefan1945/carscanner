package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import com.google.android.gms.common.Feature;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ij2 extends vg0 {
    @Override // defpackage.ne
    public final IInterface a(IBinder iBinder) {
        if (iBinder == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.common.internal.service.IClientNotificationTelemetryService");
        return iInterfaceQueryLocalInterface instanceof rk2 ? (rk2) iInterfaceQueryLocalInterface : new rk2(iBinder, "com.google.android.gms.common.internal.service.IClientNotificationTelemetryService", (byte) 0);
    }

    @Override // defpackage.ne
    public final Feature[] b() {
        return ek2.zac;
    }

    @Override // defpackage.ne
    public final String e() {
        return "com.google.android.gms.common.internal.service.IClientNotificationTelemetryService";
    }

    @Override // defpackage.ne
    public final String f() {
        return "com.google.android.gms.common.telemetry.notification.service.START";
    }

    @Override // defpackage.ne
    public final boolean g() {
        return true;
    }

    @Override // defpackage.ne, com.google.android.gms.common.api.Api.Client
    public final int getMinApkVersion() {
        return 253600000;
    }
}
