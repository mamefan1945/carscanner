package defpackage;

import android.graphics.drawable.Drawable;
import android.net.Uri;
import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gt2 extends rq2 implements kt2 {
    public static final /* synthetic */ int f = 0;
    public final Drawable a;
    public final Uri b;
    public final double c;
    public final int d;
    public final int e;

    public gt2(Drawable drawable, Uri uri, double d, int i, int i2) {
        super("com.google.android.gms.ads.internal.formats.client.INativeAdImage");
        this.a = drawable;
        this.b = uri;
        this.c = d;
        this.d = i;
        this.e = i2;
    }

    @Override // defpackage.kt2
    public final Uri a() {
        return this.b;
    }

    @Override // defpackage.kt2
    public final int b() {
        return this.e;
    }

    @Override // defpackage.kt2
    public final IObjectWrapper d() {
        return new m81(this.a);
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        if (i == 1) {
            IObjectWrapper iObjectWrapperD = d();
            parcel2.writeNoException();
            sq2.e(parcel2, iObjectWrapperD);
            return true;
        }
        if (i == 2) {
            parcel2.writeNoException();
            sq2.d(parcel2, this.b);
            return true;
        }
        if (i == 3) {
            parcel2.writeNoException();
            parcel2.writeDouble(this.c);
            return true;
        }
        if (i == 4) {
            parcel2.writeNoException();
            parcel2.writeInt(this.d);
            return true;
        }
        if (i != 5) {
            return false;
        }
        parcel2.writeNoException();
        parcel2.writeInt(this.e);
        return true;
    }

    @Override // defpackage.kt2
    public final int i() {
        return this.d;
    }

    @Override // defpackage.kt2
    public final double zzb() {
        return this.c;
    }
}
