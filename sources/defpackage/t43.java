package defpackage;

import android.os.Parcel;
import com.google.android.gms.location.LocationSettingsResponse;
import com.google.android.gms.location.LocationSettingsResult;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t43 extends jj2 {
    public final /* synthetic */ byte b;
    public final /* synthetic */ Object c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public t43(Object obj, byte b) {
        super("com.google.android.gms.location.internal.ISettingsCallbacks", (byte) 3);
        this.b = b;
        this.c = obj;
    }

    @Override // defpackage.jj2
    public final boolean i1(Parcel parcel, int i) {
        if (i != 1) {
            return false;
        }
        LocationSettingsResult locationSettingsResult = (LocationSettingsResult) pz2.a(parcel, LocationSettingsResult.CREATOR);
        pz2.c(parcel);
        byte b = this.b;
        Object obj = this.c;
        switch (b) {
            case 0:
                px2.s(locationSettingsResult.getStatus(), new LocationSettingsResponse(locationSettingsResult), (TaskCompletionSource) obj);
                return true;
            default:
                ((m33) obj).a(locationSettingsResult);
                return true;
        }
    }
}
