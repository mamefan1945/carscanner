package com.google.android.gms.maps.model;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.common.internal.safeparcel.AbstractSafeParcelable;
import defpackage.aj2;
import defpackage.e03;
import defpackage.k11;
import defpackage.nq2;
import defpackage.qf;
import defpackage.rn2;
import defpackage.tl3;
import defpackage.zq2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class TileOverlayOptions extends AbstractSafeParcelable {
    public static final Parcelable.Creator<TileOverlayOptions> CREATOR = new tl3((byte) 29);
    public zq2 a;
    public TileProvider b;
    public boolean c;
    public float d;
    public boolean e;
    public float f;

    public TileOverlayOptions(IBinder iBinder, boolean z, float f, boolean z2, float f2) {
        zq2 nq2Var;
        this.c = true;
        this.e = true;
        this.f = qf.HUE_RED;
        int i = rn2.c;
        if (iBinder == null) {
            nq2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.ITileProviderDelegate");
            nq2Var = iInterfaceQueryLocalInterface instanceof zq2 ? (zq2) iInterfaceQueryLocalInterface : new nq2(iBinder, "com.google.android.gms.maps.model.internal.ITileProviderDelegate", (byte) 3);
        }
        this.a = nq2Var;
        this.b = nq2Var != null ? new k11(this) : null;
        this.c = z;
        this.d = f;
        this.e = z2;
        this.f = f2;
    }

    public TileOverlayOptions fadeIn(boolean z) {
        this.e = z;
        return this;
    }

    public boolean getFadeIn() {
        return this.e;
    }

    public TileProvider getTileProvider() {
        return this.b;
    }

    public float getTransparency() {
        return this.f;
    }

    public float getZIndex() {
        return this.d;
    }

    public boolean isVisible() {
        return this.c;
    }

    public TileOverlayOptions tileProvider(TileProvider tileProvider) {
        e03.h(tileProvider, "tileProvider must not be null.");
        this.b = tileProvider;
        this.a = new rn2(tileProvider);
        return this;
    }

    public TileOverlayOptions transparency(float f) {
        boolean z = false;
        if (f >= qf.HUE_RED && f <= 1.0f) {
            z = true;
        }
        e03.b(z, "Transparency must be in the range [0..1]");
        this.f = f;
        return this;
    }

    public TileOverlayOptions visible(boolean z) {
        this.c = z;
        return this;
    }

    @Override // android.os.Parcelable
    public void writeToParcel(Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        zq2 zq2Var = this.a;
        aj2.p(parcel, 2, zq2Var == null ? null : zq2Var.asBinder());
        boolean zIsVisible = isVisible();
        aj2.x(parcel, 3, 4);
        parcel.writeInt(zIsVisible ? 1 : 0);
        float zIndex = getZIndex();
        aj2.x(parcel, 4, 4);
        parcel.writeFloat(zIndex);
        boolean fadeIn = getFadeIn();
        aj2.x(parcel, 5, 4);
        parcel.writeInt(fadeIn ? 1 : 0);
        float transparency = getTransparency();
        aj2.x(parcel, 6, 4);
        parcel.writeFloat(transparency);
        aj2.A(parcel, iZ);
    }

    public TileOverlayOptions zIndex(float f) {
        this.d = f;
        return this;
    }

    public TileOverlayOptions() {
        this.c = true;
        this.e = true;
        this.f = qf.HUE_RED;
    }
}
