package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.ads.AdError;
import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.ResponseInfo;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class j73 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<j73> CREATOR = new ro2(13);
    public final int zza;
    public final String zzb;
    public final String zzc;
    public j73 zzd;
    public IBinder zze;

    public j73(int i, String str, String str2, j73 j73Var, IBinder iBinder) {
        this.zza = i;
        this.zzb = str;
        this.zzc = str2;
        this.zzd = j73Var;
        this.zze = iBinder;
    }

    public final AdError a() {
        AdError adError;
        j73 j73Var = this.zzd;
        if (j73Var == null) {
            adError = null;
        } else {
            String str = j73Var.zzc;
            adError = new AdError(j73Var.zza, j73Var.zzb, str);
        }
        return new AdError(this.zza, this.zzb, this.zzc, adError);
    }

    public final LoadAdError b() {
        AdError adError;
        y63 p63Var;
        j73 j73Var = this.zzd;
        if (j73Var == null) {
            adError = null;
        } else {
            adError = new AdError(j73Var.zza, j73Var.zzb, j73Var.zzc);
        }
        int i = this.zza;
        String str = this.zzb;
        String str2 = this.zzc;
        IBinder iBinder = this.zze;
        if (iBinder == null) {
            p63Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IResponseInfo");
            p63Var = iInterfaceQueryLocalInterface instanceof y63 ? (y63) iInterfaceQueryLocalInterface : new p63(iBinder);
        }
        return new LoadAdError(i, str, str2, adError, p63Var != null ? new ResponseInfo(p63Var) : null);
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        int i2 = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.x(parcel, 1, 4);
        parcel.writeInt(i2);
        aj2.s(parcel, 2, this.zzb);
        aj2.s(parcel, 3, this.zzc);
        aj2.r(parcel, 4, this.zzd, i);
        aj2.p(parcel, 5, this.zze);
        aj2.A(parcel, iZ);
    }
}
