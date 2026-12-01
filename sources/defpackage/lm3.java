package defpackage;

import android.os.Parcel;
import com.google.android.gms.location.LocationAvailability;
import com.google.android.gms.location.LocationResult;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class lm3 extends jj2 implements qm3 {
    public static final /* synthetic */ int b = 0;

    @Override // defpackage.jj2
    public final boolean i1(Parcel parcel, int i) {
        if (i == 1) {
            LocationResult locationResult = (LocationResult) pz2.a(parcel, LocationResult.CREATOR);
            pz2.c(parcel);
            ((n63) this).c.a().notifyListener(new z53(locationResult));
            return true;
        }
        if (i != 2) {
            if (i != 3) {
                return false;
            }
            ((n63) this).d();
            return true;
        }
        LocationAvailability locationAvailability = (LocationAvailability) pz2.a(parcel, LocationAvailability.CREATOR);
        pz2.c(parcel);
        ((n63) this).c.a().notifyListener(new d63(locationAvailability));
        return true;
    }
}
