package defpackage;

import android.content.Context;
import com.google.android.gms.common.api.GoogleApi;
import com.google.android.gms.common.api.internal.ListenerHolder;
import com.google.android.gms.common.api.internal.RegistrationMethods;
import com.google.android.gms.common.api.internal.a;
import com.google.android.gms.location.DeviceOrientationListener;
import com.google.android.gms.location.DeviceOrientationRequest;
import com.google.android.gms.location.FusedOrientationProviderClient;
import com.google.android.gms.tasks.Task;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g13 extends GoogleApi implements FusedOrientationProviderClient {
    public static final /* synthetic */ int zza = 0;

    @Override // com.google.android.gms.common.api.GoogleApi
    public final String getApiFallbackAttributionTag(Context context) {
        return null;
    }

    @Override // com.google.android.gms.location.FusedOrientationProviderClient
    public final Task removeOrientationUpdates(DeviceOrientationListener deviceOrientationListener) {
        return doUnregisterEventListener(a.c(deviceOrientationListener, "DeviceOrientationListener"), 2440).continueWith(g8.f, wx2.e);
    }

    @Override // com.google.android.gms.location.FusedOrientationProviderClient
    public final Task requestOrientationUpdates(DeviceOrientationRequest deviceOrientationRequest, Executor executor, DeviceOrientationListener deviceOrientationListener) {
        ListenerHolder listenerHolderB = a.b(deviceOrientationListener, "DeviceOrientationListener", executor);
        gv2 gv2Var = new gv2(listenerHolderB, deviceOrientationRequest, (byte) 1);
        return doRegisterEventListener(RegistrationMethods.builder().register(gv2Var).unregister(new yq2(listenerHolderB, (byte) 2)).withHolder(listenerHolderB).setMethodKey(2434).build());
    }
}
