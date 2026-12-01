package defpackage;

import android.content.Context;
import android.os.Parcel;
import android.os.Parcelable;
import android.util.DisplayMetrics;
import android.util.TypedValue;
import android.view.Display;
import android.view.WindowManager;
import com.google.android.gms.ads.AdSize;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hk3 extends AbstractSafeParcelable {
    public static final Parcelable.Creator<hk3> CREATOR = new ro2(26);
    public final String zza;
    public final int zzb;
    public final int zzc;
    public final boolean zzd;
    public final int zze;
    public final int zzf;
    public final hk3[] zzg;
    public final boolean zzh;
    public final boolean zzi;
    public boolean zzj;
    public boolean zzk;
    public boolean zzl;
    public boolean zzm;
    public boolean zzn;
    public boolean zzo;

    /* JADX WARN: Code duplicated, block: B:36:0x00de  */
    public hk3(Context context, AdSize[] adSizeArr) {
        int width;
        int height;
        int i;
        int i2;
        String str;
        int dimensionPixelSize;
        AdSize adSize = adSizeArr[0];
        this.zzd = false;
        boolean zIsFluid = adSize.isFluid();
        this.zzi = zIsFluid;
        this.zzm = adSize.d;
        boolean z = adSize.e;
        this.zzn = z;
        boolean z2 = adSize.g;
        this.zzo = z2;
        if (zIsFluid) {
            AdSize adSize2 = AdSize.BANNER;
            width = adSize2.getWidth();
            this.zze = width;
            height = adSize2.getHeight();
            this.zzb = height;
        } else if (z) {
            width = adSize.getWidth();
            this.zze = width;
            height = adSize.f;
            this.zzb = height;
        } else if (z2) {
            width = adSize.getWidth();
            this.zze = width;
            height = adSize.h;
            this.zzb = height;
        } else {
            width = adSize.getWidth();
            this.zze = width;
            height = adSize.getHeight();
            this.zzb = height;
        }
        int i3 = width;
        int i4 = height;
        boolean z3 = i3 == -1;
        boolean z4 = height == -2;
        DisplayMetrics displayMetrics = context.getResources().getDisplayMetrics();
        if (z3) {
            ea3 ea3Var = is2.e.a;
            if (context.getResources().getConfiguration().orientation != 2) {
                dimensionPixelSize = displayMetrics.widthPixels;
                this.zzf = dimensionPixelSize;
            } else {
                DisplayMetrics displayMetrics2 = context.getResources().getDisplayMetrics();
                if (((int) (displayMetrics2.heightPixels / displayMetrics2.density)) < 600) {
                    DisplayMetrics displayMetrics3 = context.getResources().getDisplayMetrics();
                    WindowManager windowManager = (WindowManager) context.getSystemService("window");
                    if (windowManager != null) {
                        Display defaultDisplay = windowManager.getDefaultDisplay();
                        defaultDisplay.getRealMetrics(displayMetrics3);
                        int i5 = displayMetrics3.heightPixels;
                        int i6 = displayMetrics3.widthPixels;
                        defaultDisplay.getMetrics(displayMetrics3);
                        int i7 = displayMetrics3.heightPixels;
                        int i8 = displayMetrics3.widthPixels;
                        if (i7 == i5 && i8 == i6) {
                            int i9 = displayMetrics.widthPixels;
                            int identifier = context.getResources().getIdentifier("navigation_bar_width", "dimen", "android");
                            dimensionPixelSize = i9 - (identifier > 0 ? context.getResources().getDimensionPixelSize(identifier) : 0);
                            this.zzf = dimensionPixelSize;
                        } else {
                            dimensionPixelSize = displayMetrics.widthPixels;
                            this.zzf = dimensionPixelSize;
                        }
                    } else {
                        dimensionPixelSize = displayMetrics.widthPixels;
                        this.zzf = dimensionPixelSize;
                    }
                } else {
                    dimensionPixelSize = displayMetrics.widthPixels;
                    this.zzf = dimensionPixelSize;
                }
            }
            double d = dimensionPixelSize / displayMetrics.density;
            i = (int) d;
            if (d - ((double) i) >= 0.01d) {
                i++;
            }
        } else {
            ea3 ea3Var2 = is2.e.a;
            this.zzf = (int) TypedValue.applyDimension(1, i3, displayMetrics);
            i = i3;
        }
        if (z4) {
            int i10 = (int) (displayMetrics.heightPixels / displayMetrics.density);
            i2 = i10 <= 400 ? 32 : i10 <= 720 ? 50 : 90;
        } else {
            i2 = i4;
        }
        this.zzc = (int) TypedValue.applyDimension(1, i2, displayMetrics);
        if (z3 || z4) {
            this.zza = i + "x" + i2 + "_as";
        } else {
            if (this.zzn || this.zzo) {
                str = i3 + "x" + i4 + "_as";
            } else if (zIsFluid) {
                str = "320x50_mb";
            } else {
                this.zza = adSize.c;
            }
            this.zza = str;
        }
        int length = adSizeArr.length;
        if (length > 1) {
            this.zzg = new hk3[length];
            for (int i11 = 0; i11 < adSizeArr.length; i11++) {
                this.zzg[i11] = new hk3(context, adSizeArr[i11]);
            }
        } else {
            this.zzg = null;
        }
        this.zzh = false;
        this.zzj = false;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        String str = this.zza;
        int iZ = aj2.z(parcel, 20293);
        aj2.s(parcel, 2, str);
        int i2 = this.zzb;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i2);
        int i3 = this.zzc;
        aj2.x(parcel, 4, 4);
        parcel.writeInt(i3);
        boolean z = this.zzd;
        aj2.x(parcel, 5, 4);
        parcel.writeInt(z ? 1 : 0);
        int i4 = this.zze;
        aj2.x(parcel, 6, 4);
        parcel.writeInt(i4);
        int i5 = this.zzf;
        aj2.x(parcel, 7, 4);
        parcel.writeInt(i5);
        aj2.u(parcel, 8, this.zzg, i);
        boolean z2 = this.zzh;
        aj2.x(parcel, 9, 4);
        parcel.writeInt(z2 ? 1 : 0);
        boolean z3 = this.zzi;
        aj2.x(parcel, 10, 4);
        parcel.writeInt(z3 ? 1 : 0);
        boolean z4 = this.zzj;
        aj2.x(parcel, 11, 4);
        parcel.writeInt(z4 ? 1 : 0);
        boolean z5 = this.zzk;
        aj2.x(parcel, 12, 4);
        parcel.writeInt(z5 ? 1 : 0);
        boolean z6 = this.zzl;
        aj2.x(parcel, 13, 4);
        parcel.writeInt(z6 ? 1 : 0);
        boolean z7 = this.zzm;
        aj2.x(parcel, 14, 4);
        parcel.writeInt(z7 ? 1 : 0);
        boolean z8 = this.zzn;
        aj2.x(parcel, 15, 4);
        parcel.writeInt(z8 ? 1 : 0);
        boolean z9 = this.zzo;
        aj2.x(parcel, 16, 4);
        parcel.writeInt(z9 ? 1 : 0);
        aj2.A(parcel, iZ);
    }

    public hk3(Context context, AdSize adSize) {
        this(context, new AdSize[]{adSize});
    }

    public hk3(String str, int i, int i2, boolean z, int i3, int i4, hk3[] hk3VarArr, boolean z2, boolean z3, boolean z4, boolean z5, boolean z6, boolean z7, boolean z8, boolean z9) {
        this.zza = str;
        this.zzb = i;
        this.zzc = i2;
        this.zzd = z;
        this.zze = i3;
        this.zzf = i4;
        this.zzg = hk3VarArr;
        this.zzh = z2;
        this.zzi = z3;
        this.zzj = z4;
        this.zzk = z5;
        this.zzl = z6;
        this.zzm = z7;
        this.zzn = z8;
        this.zzo = z9;
    }
}
