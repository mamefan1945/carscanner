package defpackage;

import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.GoogleApi;
import com.google.android.gms.common.api.internal.TaskApiCall;
import com.google.android.gms.tasks.Task;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cl2 extends GoogleApi {
    public static final Api k = new Api("ClientTelemetry.API", new bl2(), new Api.ClientKey());
    public static final /* synthetic */ int zab = 0;

    public final Task b(g12 g12Var) {
        TaskApiCall.Builder builder = TaskApiCall.builder();
        builder.setFeatures(ek2.zaa);
        builder.setAutoResolveMissingFeatures(false);
        builder.run(new k11(g12Var, (byte) 22));
        return doBestEffortWrite(builder.build());
    }
}
