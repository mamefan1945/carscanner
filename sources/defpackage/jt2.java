package defpackage;

import android.net.Uri;
import android.os.IBinder;
import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jt2 extends bj2 implements kt2 {
    public jt2(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.formats.client.INativeAdImage", (byte) 5);
    }

    @Override // defpackage.kt2
    public final Uri a() {
        Parcel parcelM1 = m1(i1(), 2);
        Uri uri = (Uri) sq2.a(parcelM1, Uri.CREATOR);
        parcelM1.recycle();
        return uri;
    }

    @Override // defpackage.kt2
    public final int b() {
        Parcel parcelM1 = m1(i1(), 5);
        int i = parcelM1.readInt();
        parcelM1.recycle();
        return i;
    }

    @Override // defpackage.kt2
    public final IObjectWrapper d() {
        return kr2.c(m1(i1(), 1));
    }

    @Override // defpackage.kt2
    public final int i() {
        Parcel parcelM1 = m1(i1(), 4);
        int i = parcelM1.readInt();
        parcelM1.recycle();
        return i;
    }

    @Override // defpackage.kt2
    public final double zzb() {
        Parcel parcelM1 = m1(i1(), 3);
        double d = parcelM1.readDouble();
        parcelM1.recycle();
        return d;
    }
}
