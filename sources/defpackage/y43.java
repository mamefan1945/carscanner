package defpackage;

import android.location.Location;
import android.os.Parcel;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.location.LocationAvailability;
import com.google.android.gms.tasks.TaskCompletionSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y43 extends jj2 {
    public final /* synthetic */ byte b;
    public final /* synthetic */ TaskCompletionSource c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public y43(TaskCompletionSource taskCompletionSource, byte b) {
        super("com.google.android.gms.location.internal.IGeofencerCallbacks", (byte) 3);
        this.b = b;
        switch (b) {
            case 1:
                this.c = taskCompletionSource;
                super("com.google.android.gms.location.internal.ILocationStatusCallback", (byte) 3);
                break;
            case 2:
                this.c = taskCompletionSource;
                super("com.google.android.gms.location.internal.ILocationAvailabilityStatusCallback", (byte) 3);
                break;
            case 3:
                this.c = taskCompletionSource;
                super("com.google.android.gms.location.internal.IBooleanStatusCallback", (byte) 3);
                break;
            default:
                this.c = taskCompletionSource;
                break;
        }
    }

    @Override // defpackage.jj2
    public final boolean i1(Parcel parcel, int i) {
        byte b = this.b;
        TaskCompletionSource taskCompletionSource = this.c;
        switch (b) {
            case 0:
                int i2 = 13;
                if (i == 1) {
                    int i3 = parcel.readInt();
                    parcel.createStringArray();
                    pz2.c(parcel);
                    if (i3 == 0 || (i3 >= 1000 && i3 < 1006)) {
                        i2 = i3;
                    }
                    px2.s(new Status(i2), null, taskCompletionSource);
                    return true;
                }
                if (i == 2) {
                    int i4 = parcel.readInt();
                    parcel.createStringArray();
                    pz2.c(parcel);
                    if (i4 == 0 || (i4 >= 1000 && i4 < 1006)) {
                        i2 = i4;
                    }
                    px2.s(new Status(i2), null, taskCompletionSource);
                    return true;
                }
                if (i != 3) {
                    return false;
                }
                int i5 = parcel.readInt();
                pz2.c(parcel);
                if (i5 == 0 || (i5 >= 1000 && i5 < 1006)) {
                    i2 = i5;
                }
                px2.s(new Status(i2), null, taskCompletionSource);
                return true;
            case 1:
                if (i != 1) {
                    return false;
                }
                Status status = (Status) pz2.a(parcel, Status.CREATOR);
                Location location = (Location) pz2.a(parcel, Location.CREATOR);
                pz2.c(parcel);
                px2.s(status, location, taskCompletionSource);
                return true;
            case 2:
                if (i != 1) {
                    return false;
                }
                Status status2 = (Status) pz2.a(parcel, Status.CREATOR);
                LocationAvailability locationAvailability = (LocationAvailability) pz2.a(parcel, LocationAvailability.CREATOR);
                pz2.c(parcel);
                px2.s(status2, locationAvailability, taskCompletionSource);
                return true;
            default:
                if (i != 1) {
                    return false;
                }
                Status status3 = (Status) pz2.a(parcel, Status.CREATOR);
                boolean z = parcel.readInt() != 0;
                pz2.c(parcel);
                px2.s(status3, Boolean.valueOf(z), taskCompletionSource);
                return true;
        }
    }
}
