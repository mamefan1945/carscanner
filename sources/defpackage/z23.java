package defpackage;

import android.app.PendingIntent;
import com.google.android.gms.common.api.GoogleApi;
import com.google.android.gms.common.api.internal.TaskApiCall;
import com.google.android.gms.location.GeofencingClient;
import com.google.android.gms.location.GeofencingRequest;
import com.google.android.gms.tasks.Task;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z23 extends GoogleApi implements GeofencingClient {
    public static final /* synthetic */ int zza = 0;

    @Override // com.google.android.gms.location.GeofencingClient
    public final Task addGeofences(GeofencingRequest geofencingRequest, PendingIntent pendingIntent) {
        return doWrite(TaskApiCall.builder().run(new k23(geofencingRequest, pendingIntent)).setMethodKey(2424).build());
    }

    @Override // com.google.android.gms.location.GeofencingClient
    public final Task removeGeofences(List list) {
        return doWrite(TaskApiCall.builder().run(new qw2(list, (byte) 8)).setMethodKey(2425).build());
    }

    @Override // com.google.android.gms.location.GeofencingClient
    public final Task removeGeofences(PendingIntent pendingIntent) {
        return doWrite(TaskApiCall.builder().run(new az2(pendingIntent, (byte) 1)).setMethodKey(2425).build());
    }
}
