package defpackage;

import android.os.RemoteException;
import com.google.android.gms.common.api.internal.a;
import com.google.android.gms.location.LocationCallback;
import com.google.android.gms.location.LocationResult;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b53 extends LocationCallback {
    public final /* synthetic */ TaskCompletionSource a;
    public final /* synthetic */ e73 b;

    public b53(e73 e73Var, TaskCompletionSource taskCompletionSource) {
        this.a = taskCompletionSource;
        this.b = e73Var;
    }

    @Override // com.google.android.gms.location.LocationCallback
    public final void onLocationResult(LocationResult locationResult) {
        this.a.trySetResult(locationResult.getLastLocation());
        try {
            this.b.y(a.c(this, "GetCurrentLocation"), false, new TaskCompletionSource());
        } catch (RemoteException unused) {
        }
    }
}
