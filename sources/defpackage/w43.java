package defpackage;

import android.app.Activity;
import android.content.Intent;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w43 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<w43> CREATOR = new ro2(8);
    public final int zza;
    public final String zzb;
    public final Intent zzc;

    public w43(int i, String str, Intent intent) {
        this.zza = i;
        this.zzb = str;
        this.zzc = intent;
    }

    public static w43 a(Activity activity) {
        return new w43(activity.hashCode(), activity.getClass().getCanonicalName(), activity.getIntent());
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof w43)) {
            return false;
        }
        w43 w43Var = (w43) obj;
        return this.zza == w43Var.zza && Objects.equals(this.zzb, w43Var.zzb) && Objects.equals(this.zzc, w43Var.zzc);
    }

    public final int hashCode() {
        return this.zza;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int i2 = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(i2);
        aj2.s(parcel, 2, this.zzb);
        aj2.r(parcel, 3, this.zzc, i);
        aj2.A(parcel, iZ);
    }
}
