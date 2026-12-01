package defpackage;

import com.google.android.gms.common.api.GoogleApi;
import com.google.android.gms.common.api.internal.TaskApiCall;
import com.google.android.gms.location.LocationSettingsRequest;
import com.google.android.gms.location.SettingsClient;
import com.google.android.gms.tasks.Task;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class k43 extends GoogleApi implements SettingsClient {
    public static final /* synthetic */ int zza = 0;

    @Override // com.google.android.gms.location.SettingsClient
    public final Task checkLocationSettings(LocationSettingsRequest locationSettingsRequest) {
        return doRead(TaskApiCall.builder().run(new qw2(locationSettingsRequest, (byte) 9)).setMethodKey(2426).build());
    }

    @Override // com.google.android.gms.location.SettingsClient
    public final Task isGoogleLocationAccuracyEnabled() {
        return doRead(TaskApiCall.builder().run(gy2.g).setMethodKey(2444).setFeatures(qi3.zzm).build());
    }
}
