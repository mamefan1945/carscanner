package defpackage;

import android.app.PendingIntent;
import android.content.Intent;
import android.os.Bundle;
import android.os.IBinder;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.gms.ads.formats.AdManagerAdViewOptions;
import com.google.android.gms.common.Feature;
import com.google.android.gms.common.api.Scope;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.location.DeviceOrientationRequest;
import com.google.android.gms.location.GeofencingRequest;
import com.google.android.gms.location.LocationRequest;
import com.google.android.gms.maps.model.Cap;
import com.google.android.gms.maps.model.FeatureStyle;
import com.google.android.gms.maps.model.GroundOverlayOptions;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.LatLngBounds;
import com.google.android.gms.maps.model.MapStyleOptions;
import com.google.android.gms.maps.model.PatternItem;
import com.google.android.gms.maps.model.PolylineOptions;
import com.google.android.gms.maps.model.StyleSpan;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ro2 implements Parcelable.Creator {
    public final /* synthetic */ byte a;

    public /* synthetic */ ro2(byte b) {
        this.a = b;
    }

    @Override // android.os.Parcelable.Creator
    public final Object createFromParcel(Parcel parcel) {
        long jX = 0;
        int iV = 0;
        int iV2 = 0;
        int iV3 = 0;
        boolean zP = false;
        int iV4 = 0;
        boolean zP2 = false;
        boolean zP3 = false;
        int iV5 = 0;
        int iV6 = 0;
        int iV7 = 0;
        int iV8 = 0;
        boolean zP4 = false;
        int iV9 = 0;
        IBinder iBinderU = null;
        Float fT = null;
        ArrayList arrayListJ = null;
        String strG = null;
        Status status = null;
        LatLng latLng = null;
        Bundle bundleE = null;
        Integer numW = null;
        IBinder iBinderU2 = null;
        String strG2 = null;
        String strG3 = null;
        String strG4 = null;
        String strG5 = null;
        String strG6 = null;
        switch (this.a) {
            case 0:
                int iC = ah2.C(parcel);
                long jX2 = -1;
                long jX3 = -1;
                int iV10 = 1;
                int iV11 = 1;
                while (parcel.dataPosition() < iC) {
                    int i = parcel.readInt();
                    char c = (char) i;
                    if (c == 1) {
                        iV10 = ah2.v(parcel, i);
                    } else if (c == 2) {
                        iV11 = ah2.v(parcel, i);
                    } else if (c == 3) {
                        jX2 = ah2.x(parcel, i);
                    } else if (c != 4) {
                        ah2.z(parcel, i);
                    } else {
                        jX3 = ah2.x(parcel, i);
                    }
                }
                ah2.m(parcel, iC);
                return new jo2(iV10, iV11, jX2, jX3);
            case 1:
                int iC2 = ah2.C(parcel);
                Float fT2 = null;
                while (parcel.dataPosition() < iC2) {
                    int i2 = parcel.readInt();
                    char c2 = (char) i2;
                    if (c2 == 2) {
                        iV = ah2.v(parcel, i2);
                    } else if (c2 == 3) {
                        iBinderU = ah2.u(parcel, i2);
                    } else if (c2 != 4) {
                        ah2.z(parcel, i2);
                    } else {
                        fT2 = ah2.t(parcel, i2);
                    }
                }
                ah2.m(parcel, iC2);
                return new Cap(iV, iBinderU, fT2);
            case 2:
                int iC3 = ah2.C(parcel);
                int iV12 = 0;
                boolean zP5 = false;
                int iV13 = 0;
                boolean zP6 = false;
                int iV14 = 0;
                boolean zP7 = false;
                int iV15 = 0;
                int iV16 = 0;
                boolean zP8 = false;
                int iV17 = 0;
                tb3 tb3Var = null;
                while (parcel.dataPosition() < iC3) {
                    int i3 = parcel.readInt();
                    switch ((char) i3) {
                        case 1:
                            iV12 = ah2.v(parcel, i3);
                            break;
                        case 2:
                            zP5 = ah2.p(parcel, i3);
                            break;
                        case 3:
                            iV13 = ah2.v(parcel, i3);
                            break;
                        case 4:
                            zP6 = ah2.p(parcel, i3);
                            break;
                        case 5:
                            iV14 = ah2.v(parcel, i3);
                            break;
                        case 6:
                            tb3Var = (tb3) ah2.f(parcel, i3, tb3.CREATOR);
                            break;
                        case 7:
                            zP7 = ah2.p(parcel, i3);
                            break;
                        case '\b':
                            iV15 = ah2.v(parcel, i3);
                            break;
                        case '\t':
                            iV16 = ah2.v(parcel, i3);
                            break;
                        case '\n':
                            zP8 = ah2.p(parcel, i3);
                            break;
                        case 11:
                            iV17 = ah2.v(parcel, i3);
                            break;
                        default:
                            ah2.z(parcel, i3);
                            break;
                    }
                }
                ah2.m(parcel, iC3);
                return new ht2(iV12, zP5, iV13, zP6, iV14, tb3Var, zP7, iV15, iV16, zP8, iV17);
            case 3:
                int iC4 = ah2.C(parcel);
                Bundle bundleE2 = null;
                while (parcel.dataPosition() < iC4) {
                    int i4 = parcel.readInt();
                    char c3 = (char) i4;
                    if (c3 == 1) {
                        strG6 = ah2.g(parcel, i4);
                    } else if (c3 != 2) {
                        ah2.z(parcel, i4);
                    } else {
                        bundleE2 = ah2.e(parcel, i4);
                    }
                }
                ah2.m(parcel, iC4);
                return new bv2(strG6, bundleE2);
            case 4:
                int iC5 = ah2.C(parcel);
                int iV18 = 0;
                int iV19 = 0;
                while (parcel.dataPosition() < iC5) {
                    int i5 = parcel.readInt();
                    char c4 = (char) i5;
                    if (c4 == 1) {
                        iV9 = ah2.v(parcel, i5);
                    } else if (c4 == 2) {
                        iV18 = ah2.v(parcel, i5);
                    } else if (c4 != 3) {
                        ah2.z(parcel, i5);
                    } else {
                        iV19 = ah2.v(parcel, i5);
                    }
                }
                ah2.m(parcel, iC5);
                return new sw2(iV9, iV18, iV19);
            case 5:
                int iC6 = ah2.C(parcel);
                String strG7 = null;
                while (parcel.dataPosition() < iC6) {
                    int i6 = parcel.readInt();
                    char c5 = (char) i6;
                    if (c5 == 1) {
                        strG5 = ah2.g(parcel, i6);
                    } else if (c5 != 2) {
                        ah2.z(parcel, i6);
                    } else {
                        strG7 = ah2.g(parcel, i6);
                    }
                }
                ah2.m(parcel, iC6);
                return new ry2(strG5, strG7);
            case 6:
                int iC7 = ah2.C(parcel);
                while (parcel.dataPosition() < iC7) {
                    int i7 = parcel.readInt();
                    if (((char) i7) != 1) {
                        ah2.z(parcel, i7);
                    } else {
                        zP4 = ah2.p(parcel, i7);
                    }
                }
                ah2.m(parcel, iC7);
                return new AdManagerAdViewOptions(zP4);
            case 7:
                int iC8 = ah2.C(parcel);
                while (parcel.dataPosition() < iC8) {
                    int i8 = parcel.readInt();
                    char c6 = (char) i8;
                    if (c6 == 1) {
                        iV8 = ah2.v(parcel, i8);
                    } else if (c6 != 2) {
                        ah2.z(parcel, i8);
                    } else {
                        strG4 = ah2.g(parcel, i8);
                    }
                }
                ah2.m(parcel, iC8);
                return new Scope(iV8, strG4);
            case 8:
                int iC9 = ah2.C(parcel);
                Intent intent = null;
                while (parcel.dataPosition() < iC9) {
                    int i9 = parcel.readInt();
                    char c7 = (char) i9;
                    if (c7 == 1) {
                        iV7 = ah2.v(parcel, i9);
                    } else if (c7 == 2) {
                        strG3 = ah2.g(parcel, i9);
                    } else if (c7 != 3) {
                        ah2.z(parcel, i9);
                    } else {
                        intent = (Intent) ah2.f(parcel, i9, Intent.CREATOR);
                    }
                }
                ah2.m(parcel, iC9);
                return new w43(iV7, strG3, intent);
            case 9:
                int iC10 = ah2.C(parcel);
                int iV20 = 0;
                IBinder iBinderU3 = null;
                IBinder iBinderU4 = null;
                PendingIntent pendingIntent = null;
                String strG8 = null;
                while (parcel.dataPosition() < iC10) {
                    int i10 = parcel.readInt();
                    char c8 = (char) i10;
                    if (c8 == 1) {
                        iV20 = ah2.v(parcel, i10);
                    } else if (c8 == 2) {
                        iBinderU3 = ah2.u(parcel, i10);
                    } else if (c8 == 3) {
                        iBinderU4 = ah2.u(parcel, i10);
                    } else if (c8 == 4) {
                        pendingIntent = (PendingIntent) ah2.f(parcel, i10, PendingIntent.CREATOR);
                    } else if (c8 != 6) {
                        ah2.z(parcel, i10);
                    } else {
                        strG8 = ah2.g(parcel, i10);
                    }
                }
                ah2.m(parcel, iC10);
                return new a83(iV20, iBinderU3, iBinderU4, pendingIntent, strG8);
            case 10:
                int iC11 = ah2.C(parcel);
                long jX4 = Long.MAX_VALUE;
                boolean zP9 = false;
                boolean zP10 = false;
                boolean zP11 = false;
                boolean zP12 = false;
                LocationRequest locationRequest = null;
                ArrayList arrayListJ2 = null;
                while (parcel.dataPosition() < iC11) {
                    int i11 = parcel.readInt();
                    char c9 = (char) i11;
                    if (c9 == 1) {
                        locationRequest = (LocationRequest) ah2.f(parcel, i11, LocationRequest.CREATOR);
                    } else if (c9 == 5) {
                        arrayListJ2 = ah2.j(parcel, i11, un.CREATOR);
                    } else if (c9 == '\b') {
                        zP9 = ah2.p(parcel, i11);
                    } else if (c9 != '\t') {
                        switch (c9) {
                            case 11:
                                zP11 = ah2.p(parcel, i11);
                                break;
                            case '\f':
                                zP12 = ah2.p(parcel, i11);
                                break;
                            case '\r':
                                ah2.g(parcel, i11);
                                break;
                            case 14:
                                jX4 = ah2.x(parcel, i11);
                                break;
                            default:
                                ah2.z(parcel, i11);
                                break;
                        }
                    } else {
                        zP10 = ah2.p(parcel, i11);
                    }
                }
                ah2.m(parcel, iC11);
                return new e83(locationRequest, arrayListJ2, zP9, zP10, zP11, zP12, jX4);
            case 11:
                int iC12 = ah2.C(parcel);
                float fS = 0.0f;
                long jX5 = 0;
                int iV21 = -1;
                double dR = 0.0d;
                double dR2 = 0.0d;
                int iV22 = 0;
                short s = 0;
                int iV23 = 0;
                String strG9 = null;
                while (parcel.dataPosition() < iC12) {
                    int i12 = parcel.readInt();
                    switch ((char) i12) {
                        case 1:
                            strG9 = ah2.g(parcel, i12);
                            break;
                        case 2:
                            jX5 = ah2.x(parcel, i12);
                            break;
                        case 3:
                            ah2.E(parcel, i12, 4);
                            s = (short) parcel.readInt();
                            break;
                        case 4:
                            dR = ah2.r(parcel, i12);
                            break;
                        case 5:
                            dR2 = ah2.r(parcel, i12);
                            break;
                        case 6:
                            fS = ah2.s(parcel, i12);
                            break;
                        case 7:
                            iV22 = ah2.v(parcel, i12);
                            break;
                        case '\b':
                            iV23 = ah2.v(parcel, i12);
                            break;
                        case '\t':
                            iV21 = ah2.v(parcel, i12);
                            break;
                        default:
                            ah2.z(parcel, i12);
                            break;
                    }
                }
                ah2.m(parcel, iC12);
                return new r83(strG9, iV22, s, dR, dR2, fS, jX5, iV23, iV21);
            case 12:
                int iC13 = ah2.C(parcel);
                int iV24 = 0;
                while (parcel.dataPosition() < iC13) {
                    int i13 = parcel.readInt();
                    char c10 = (char) i13;
                    if (c10 == 1) {
                        iV6 = ah2.v(parcel, i13);
                    } else if (c10 == 2) {
                        iV24 = ah2.v(parcel, i13);
                    } else if (c10 != 3) {
                        ah2.z(parcel, i13);
                    } else {
                        strG2 = ah2.g(parcel, i13);
                    }
                }
                ah2.m(parcel, iC13);
                return new da3(iV6, iV24, strG2);
            case 13:
                int iC14 = ah2.C(parcel);
                int iV25 = 0;
                String strG10 = null;
                String strG11 = null;
                j73 j73Var = null;
                IBinder iBinderU5 = null;
                while (parcel.dataPosition() < iC14) {
                    int i14 = parcel.readInt();
                    char c11 = (char) i14;
                    if (c11 == 1) {
                        iV25 = ah2.v(parcel, i14);
                    } else if (c11 == 2) {
                        strG10 = ah2.g(parcel, i14);
                    } else if (c11 == 3) {
                        strG11 = ah2.g(parcel, i14);
                    } else if (c11 == 4) {
                        j73Var = (j73) ah2.f(parcel, i14, j73.CREATOR);
                    } else if (c11 != 5) {
                        ah2.z(parcel, i14);
                    } else {
                        iBinderU5 = ah2.u(parcel, i14);
                    }
                }
                ah2.m(parcel, iC14);
                return new j73(iV25, strG10, strG11, j73Var, iBinderU5);
            case 14:
                int iC15 = ah2.C(parcel);
                int iV26 = 0;
                while (parcel.dataPosition() < iC15) {
                    int i15 = parcel.readInt();
                    char c12 = (char) i15;
                    if (c12 == 1) {
                        iV5 = ah2.v(parcel, i15);
                    } else if (c12 != 2) {
                        ah2.z(parcel, i15);
                    } else {
                        iV26 = ah2.v(parcel, i15);
                    }
                }
                ah2.m(parcel, iC15);
                return new nb3(iV5, iV26);
            case 15:
                int iC16 = ah2.C(parcel);
                boolean zP13 = false;
                boolean zP14 = false;
                while (parcel.dataPosition() < iC16) {
                    int i16 = parcel.readInt();
                    char c13 = (char) i16;
                    if (c13 == 2) {
                        zP3 = ah2.p(parcel, i16);
                    } else if (c13 == 3) {
                        zP13 = ah2.p(parcel, i16);
                    } else if (c13 != 4) {
                        ah2.z(parcel, i16);
                    } else {
                        zP14 = ah2.p(parcel, i16);
                    }
                }
                ah2.m(parcel, iC16);
                return new tb3(zP3, zP13, zP14);
            case 16:
                int iC17 = ah2.C(parcel);
                IBinder iBinderU6 = null;
                while (parcel.dataPosition() < iC17) {
                    int i17 = parcel.readInt();
                    char c14 = (char) i17;
                    if (c14 == 1) {
                        zP2 = ah2.p(parcel, i17);
                    } else if (c14 == 2) {
                        iBinderU2 = ah2.u(parcel, i17);
                    } else if (c14 != 3) {
                        ah2.z(parcel, i17);
                    } else {
                        iBinderU6 = ah2.u(parcel, i17);
                    }
                }
                ah2.m(parcel, iC17);
                return new ke1(zP2, iBinderU2, iBinderU6);
            case 17:
                int iC18 = ah2.C(parcel);
                Integer numW2 = null;
                Float fT3 = null;
                Float fT4 = null;
                while (parcel.dataPosition() < iC18) {
                    int i18 = parcel.readInt();
                    char c15 = (char) i18;
                    if (c15 == 1) {
                        numW = ah2.w(parcel, i18);
                    } else if (c15 == 2) {
                        numW2 = ah2.w(parcel, i18);
                    } else if (c15 == 3) {
                        fT3 = ah2.t(parcel, i18);
                    } else if (c15 != 4) {
                        ah2.z(parcel, i18);
                    } else {
                        fT4 = ah2.t(parcel, i18);
                    }
                }
                ah2.m(parcel, iC18);
                return new FeatureStyle(numW, numW2, fT3, fT4);
            case 18:
                int iC19 = ah2.C(parcel);
                Feature[] featureArr = null;
                ar arVar = null;
                while (parcel.dataPosition() < iC19) {
                    int i19 = parcel.readInt();
                    char c16 = (char) i19;
                    if (c16 == 1) {
                        bundleE = ah2.e(parcel, i19);
                    } else if (c16 == 2) {
                        featureArr = (Feature[]) ah2.i(parcel, i19, Feature.CREATOR);
                    } else if (c16 == 3) {
                        iV4 = ah2.v(parcel, i19);
                    } else if (c16 != 4) {
                        ah2.z(parcel, i19);
                    } else {
                        arVar = (ar) ah2.f(parcel, i19, ar.CREATOR);
                    }
                }
                ah2.m(parcel, iC19);
                df3 df3Var = new df3();
                df3Var.a = bundleE;
                df3Var.b = featureArr;
                df3Var.c = iV4;
                df3Var.d = arVar;
                return df3Var;
            case 19:
                int iC20 = ah2.C(parcel);
                float fS2 = 0.0f;
                float fS3 = 0.0f;
                float fS4 = 0.0f;
                float fS5 = 0.0f;
                float fS6 = 0.0f;
                float fS7 = 0.0f;
                float fS8 = 0.0f;
                boolean zP15 = false;
                boolean zP16 = false;
                IBinder iBinderU7 = null;
                LatLng latLng2 = null;
                LatLngBounds latLngBounds = null;
                while (parcel.dataPosition() < iC20) {
                    int i20 = parcel.readInt();
                    switch ((char) i20) {
                        case 2:
                            iBinderU7 = ah2.u(parcel, i20);
                            break;
                        case 3:
                            latLng2 = (LatLng) ah2.f(parcel, i20, LatLng.CREATOR);
                            break;
                        case 4:
                            fS2 = ah2.s(parcel, i20);
                            break;
                        case 5:
                            fS3 = ah2.s(parcel, i20);
                            break;
                        case 6:
                            latLngBounds = (LatLngBounds) ah2.f(parcel, i20, LatLngBounds.CREATOR);
                            break;
                        case 7:
                            fS4 = ah2.s(parcel, i20);
                            break;
                        case '\b':
                            fS5 = ah2.s(parcel, i20);
                            break;
                        case '\t':
                            zP15 = ah2.p(parcel, i20);
                            break;
                        case '\n':
                            fS6 = ah2.s(parcel, i20);
                            break;
                        case 11:
                            fS7 = ah2.s(parcel, i20);
                            break;
                        case '\f':
                            fS8 = ah2.s(parcel, i20);
                            break;
                        case '\r':
                            zP16 = ah2.p(parcel, i20);
                            break;
                        default:
                            ah2.z(parcel, i20);
                            break;
                    }
                }
                ah2.m(parcel, iC20);
                return new GroundOverlayOptions(iBinderU7, latLng2, fS2, fS3, latLngBounds, fS4, fS5, zP15, fS6, fS7, fS8, zP16);
            case 20:
                int iC21 = ah2.C(parcel);
                LatLng latLng3 = null;
                while (parcel.dataPosition() < iC21) {
                    int i21 = parcel.readInt();
                    char c17 = (char) i21;
                    if (c17 == 2) {
                        latLng = (LatLng) ah2.f(parcel, i21, LatLng.CREATOR);
                    } else if (c17 != 3) {
                        ah2.z(parcel, i21);
                    } else {
                        latLng3 = (LatLng) ah2.f(parcel, i21, LatLng.CREATOR);
                    }
                }
                ah2.m(parcel, iC21);
                return new LatLngBounds(latLng, latLng3);
            case 21:
                int iC22 = ah2.C(parcel);
                while (parcel.dataPosition() < iC22) {
                    int i22 = parcel.readInt();
                    if (((char) i22) != 1) {
                        ah2.z(parcel, i22);
                    } else {
                        status = (Status) ah2.f(parcel, i22, Status.CREATOR);
                    }
                }
                ah2.m(parcel, iC22);
                return new rg3(status);
            case 22:
                int iC23 = ah2.C(parcel);
                while (parcel.dataPosition() < iC23) {
                    int i23 = parcel.readInt();
                    char c18 = (char) i23;
                    if (c18 == 2) {
                        jX = ah2.x(parcel, i23);
                    } else if (c18 != 6) {
                        ah2.z(parcel, i23);
                    } else {
                        zP = ah2.p(parcel, i23);
                    }
                }
                ah2.m(parcel, iC23);
                return new DeviceOrientationRequest(jX, zP);
            case 23:
                int iC24 = ah2.C(parcel);
                while (parcel.dataPosition() < iC24) {
                    int i24 = parcel.readInt();
                    if (((char) i24) != 2) {
                        ah2.z(parcel, i24);
                    } else {
                        strG = ah2.g(parcel, i24);
                    }
                }
                ah2.m(parcel, iC24);
                return new MapStyleOptions(strG);
            case 24:
                int iC25 = ah2.C(parcel);
                String strG12 = null;
                while (parcel.dataPosition() < iC25) {
                    int i25 = parcel.readInt();
                    char c19 = (char) i25;
                    if (c19 == 1) {
                        arrayListJ = ah2.j(parcel, i25, r83.CREATOR);
                    } else if (c19 == 2) {
                        iV3 = ah2.v(parcel, i25);
                    } else if (c19 != 4) {
                        ah2.z(parcel, i25);
                    } else {
                        strG12 = ah2.g(parcel, i25);
                    }
                }
                ah2.m(parcel, iC25);
                return new GeofencingRequest(arrayListJ, iV3, strG12);
            case 25:
                int iC26 = ah2.C(parcel);
                while (parcel.dataPosition() < iC26) {
                    int i26 = parcel.readInt();
                    char c20 = (char) i26;
                    if (c20 == 2) {
                        iV2 = ah2.v(parcel, i26);
                    } else if (c20 != 3) {
                        ah2.z(parcel, i26);
                    } else {
                        fT = ah2.t(parcel, i26);
                    }
                }
                ah2.m(parcel, iC26);
                return new PatternItem(iV2, fT);
            case 26:
                int iC27 = ah2.C(parcel);
                int iV27 = 0;
                int iV28 = 0;
                boolean zP17 = false;
                int iV29 = 0;
                int iV30 = 0;
                boolean zP18 = false;
                boolean zP19 = false;
                boolean zP20 = false;
                boolean zP21 = false;
                boolean zP22 = false;
                boolean zP23 = false;
                boolean zP24 = false;
                boolean zP25 = false;
                String strG13 = null;
                hk3[] hk3VarArr = null;
                while (parcel.dataPosition() < iC27) {
                    int i27 = parcel.readInt();
                    switch ((char) i27) {
                        case 2:
                            strG13 = ah2.g(parcel, i27);
                            break;
                        case 3:
                            iV27 = ah2.v(parcel, i27);
                            break;
                        case 4:
                            iV28 = ah2.v(parcel, i27);
                            break;
                        case 5:
                            zP17 = ah2.p(parcel, i27);
                            break;
                        case 6:
                            iV29 = ah2.v(parcel, i27);
                            break;
                        case 7:
                            iV30 = ah2.v(parcel, i27);
                            break;
                        case '\b':
                            hk3VarArr = (hk3[]) ah2.i(parcel, i27, hk3.CREATOR);
                            break;
                        case '\t':
                            zP18 = ah2.p(parcel, i27);
                            break;
                        case '\n':
                            zP19 = ah2.p(parcel, i27);
                            break;
                        case 11:
                            zP20 = ah2.p(parcel, i27);
                            break;
                        case '\f':
                            zP21 = ah2.p(parcel, i27);
                            break;
                        case '\r':
                            zP22 = ah2.p(parcel, i27);
                            break;
                        case 14:
                            zP23 = ah2.p(parcel, i27);
                            break;
                        case 15:
                            zP24 = ah2.p(parcel, i27);
                            break;
                        case 16:
                            zP25 = ah2.p(parcel, i27);
                            break;
                        default:
                            ah2.z(parcel, i27);
                            break;
                    }
                }
                ah2.m(parcel, iC27);
                return new hk3(strG13, iV27, iV28, zP17, iV29, iV30, hk3VarArr, zP18, zP19, zP20, zP21, zP22, zP23, zP24, zP25);
            case 27:
                int iC28 = ah2.C(parcel);
                float fS9 = 0.0f;
                float fS10 = 0.0f;
                int iV31 = 0;
                boolean zP26 = false;
                boolean zP27 = false;
                boolean zP28 = false;
                int iV32 = 0;
                ArrayList arrayListJ3 = null;
                Cap cap = null;
                Cap cap2 = null;
                ArrayList arrayListJ4 = null;
                ArrayList arrayListJ5 = null;
                while (parcel.dataPosition() < iC28) {
                    int i28 = parcel.readInt();
                    switch ((char) i28) {
                        case 2:
                            arrayListJ3 = ah2.j(parcel, i28, LatLng.CREATOR);
                            break;
                        case 3:
                            fS9 = ah2.s(parcel, i28);
                            break;
                        case 4:
                            iV31 = ah2.v(parcel, i28);
                            break;
                        case 5:
                            fS10 = ah2.s(parcel, i28);
                            break;
                        case 6:
                            zP26 = ah2.p(parcel, i28);
                            break;
                        case 7:
                            zP27 = ah2.p(parcel, i28);
                            break;
                        case '\b':
                            zP28 = ah2.p(parcel, i28);
                            break;
                        case '\t':
                            cap = (Cap) ah2.f(parcel, i28, Cap.CREATOR);
                            break;
                        case '\n':
                            cap2 = (Cap) ah2.f(parcel, i28, Cap.CREATOR);
                            break;
                        case 11:
                            iV32 = ah2.v(parcel, i28);
                            break;
                        case '\f':
                            arrayListJ4 = ah2.j(parcel, i28, PatternItem.CREATOR);
                            break;
                        case '\r':
                            arrayListJ5 = ah2.j(parcel, i28, StyleSpan.CREATOR);
                            break;
                        default:
                            ah2.z(parcel, i28);
                            break;
                    }
                }
                ah2.m(parcel, iC28);
                return new PolylineOptions(arrayListJ3, fS9, iV31, fS10, zP26, zP27, zP28, cap, cap2, iV32, arrayListJ4, arrayListJ5);
            case 28:
                int iC29 = ah2.C(parcel);
                long jX6 = 0;
                String strG14 = null;
                j73 j73Var2 = null;
                Bundle bundleE3 = null;
                String strG15 = null;
                String strG16 = null;
                String strG17 = null;
                String strG18 = null;
                while (parcel.dataPosition() < iC29) {
                    int i29 = parcel.readInt();
                    switch ((char) i29) {
                        case 1:
                            strG14 = ah2.g(parcel, i29);
                            break;
                        case 2:
                            jX6 = ah2.x(parcel, i29);
                            break;
                        case 3:
                            j73Var2 = (j73) ah2.f(parcel, i29, j73.CREATOR);
                            break;
                        case 4:
                            bundleE3 = ah2.e(parcel, i29);
                            break;
                        case 5:
                            strG15 = ah2.g(parcel, i29);
                            break;
                        case 6:
                            strG16 = ah2.g(parcel, i29);
                            break;
                        case 7:
                            strG17 = ah2.g(parcel, i29);
                            break;
                        case '\b':
                            strG18 = ah2.g(parcel, i29);
                            break;
                        default:
                            ah2.z(parcel, i29);
                            break;
                    }
                }
                ah2.m(parcel, iC29);
                return new hm3(strG14, jX6, j73Var2, bundleE3, strG15, strG16, strG17, strG18);
            default:
                int iC30 = ah2.C(parcel);
                int iV33 = 0;
                int iV34 = 0;
                boolean zP29 = false;
                boolean zP30 = false;
                String strG19 = null;
                while (parcel.dataPosition() < iC30) {
                    int i30 = parcel.readInt();
                    char c21 = (char) i30;
                    if (c21 == 2) {
                        strG19 = ah2.g(parcel, i30);
                    } else if (c21 == 3) {
                        iV33 = ah2.v(parcel, i30);
                    } else if (c21 == 4) {
                        iV34 = ah2.v(parcel, i30);
                    } else if (c21 == 5) {
                        zP29 = ah2.p(parcel, i30);
                    } else if (c21 != 6) {
                        ah2.z(parcel, i30);
                    } else {
                        zP30 = ah2.p(parcel, i30);
                    }
                }
                ah2.m(parcel, iC30);
                return new sa2(strG19, iV33, iV34, zP29, zP30);
        }
    }

    @Override // android.os.Parcelable.Creator
    public final /* synthetic */ Object[] newArray(int i) {
        switch (this.a) {
            case 0:
                return new jo2[i];
            case 1:
                return new Cap[i];
            case 2:
                return new ht2[i];
            case 3:
                return new bv2[i];
            case 4:
                return new sw2[i];
            case 5:
                return new ry2[i];
            case 6:
                return new AdManagerAdViewOptions[i];
            case 7:
                return new Scope[i];
            case 8:
                return new w43[i];
            case 9:
                return new a83[i];
            case 10:
                return new e83[i];
            case 11:
                return new r83[i];
            case 12:
                return new da3[i];
            case 13:
                return new j73[i];
            case 14:
                return new nb3[i];
            case 15:
                return new tb3[i];
            case 16:
                return new ke1[i];
            case 17:
                return new FeatureStyle[i];
            case 18:
                return new df3[i];
            case 19:
                return new GroundOverlayOptions[i];
            case 20:
                return new LatLngBounds[i];
            case 21:
                return new rg3[i];
            case 22:
                return new DeviceOrientationRequest[i];
            case 23:
                return new MapStyleOptions[i];
            case 24:
                return new GeofencingRequest[i];
            case 25:
                return new PatternItem[i];
            case 26:
                return new hk3[i];
            case 27:
                return new PolylineOptions[i];
            case 28:
                return new hm3[i];
            default:
                return new sa2[i];
        }
    }
}
