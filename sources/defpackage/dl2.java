package defpackage;

import android.content.Context;
import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Looper;
import com.google.android.gms.common.Feature;
import com.google.android.gms.common.api.internal.ConnectionCallbacks;
import com.google.android.gms.common.api.internal.OnConnectionFailedListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dl2 extends vg0 {
    public final h12 D;

    public dl2(Context context, Looper looper, xq2 xq2Var, h12 h12Var, ConnectionCallbacks connectionCallbacks, OnConnectionFailedListener onConnectionFailedListener) {
        super(context, looper, 270, xq2Var, connectionCallbacks, onConnectionFailedListener);
        this.D = h12Var;
    }

    @Override // defpackage.ne
    public final IInterface a(IBinder iBinder) {
        if (iBinder == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.common.internal.service.IClientTelemetryService");
        return iInterfaceQueryLocalInterface instanceof tk2 ? (tk2) iInterfaceQueryLocalInterface : new tk2(iBinder, "com.google.android.gms.common.internal.service.IClientTelemetryService", (byte) 0);
    }

    @Override // defpackage.ne
    public final Feature[] b() {
        return ek2.zac;
    }

    @Override // defpackage.ne
    public final Bundle c() {
        this.D.getClass();
        return new Bundle();
    }

    @Override // defpackage.ne
    public final String e() {
        return "com.google.android.gms.common.internal.service.IClientTelemetryService";
    }

    @Override // defpackage.ne
    public final String f() {
        return "com.google.android.gms.common.telemetry.service.START";
    }

    @Override // defpackage.ne
    public final boolean g() {
        return true;
    }

    @Override // defpackage.ne, com.google.android.gms.common.api.Api.Client
    public final int getMinApkVersion() {
        return 203400000;
    }
}
