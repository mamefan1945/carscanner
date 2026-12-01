package defpackage;

import android.accounts.Account;
import android.app.PendingIntent;
import android.location.Location;
import android.os.Bundle;
import android.os.IBinder;
import android.os.Parcel;
import android.os.Parcelable;
import android.os.WorkSource;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.Feature;
import com.google.android.gms.common.api.Scope;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.location.CurrentLocationRequest;
import com.google.android.gms.location.DeviceOrientation;
import com.google.android.gms.location.DeviceOrientationRequest;
import com.google.android.gms.maps.model.CircleOptions;
import com.google.android.gms.maps.model.FeatureLayerOptions;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.LatLngBounds;
import com.google.android.gms.maps.model.MarkerOptions;
import com.google.android.gms.maps.model.PatternItem;
import com.google.android.gms.maps.model.PointOfInterest;
import com.google.android.gms.maps.model.StampStyle;
import com.google.android.gms.maps.model.VisibleRegion;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class eo2 implements Parcelable.Creator {
    public final /* synthetic */ byte a;

    public /* synthetic */ eo2(byte b) {
        this.a = b;
    }

    public static void a(wf0 wf0Var, Parcel parcel, int i) {
        int iZ = aj2.z(parcel, 20293);
        int i2 = wf0Var.a;
        aj2.x(parcel, 1, 4);
        parcel.writeInt(i2);
        int i3 = wf0Var.b;
        aj2.x(parcel, 2, 4);
        parcel.writeInt(i3);
        int i4 = wf0Var.c;
        aj2.x(parcel, 3, 4);
        parcel.writeInt(i4);
        aj2.s(parcel, 4, wf0Var.d);
        aj2.p(parcel, 5, wf0Var.e);
        aj2.u(parcel, 6, wf0Var.f, i);
        aj2.n(parcel, 7, wf0Var.g);
        aj2.r(parcel, 8, wf0Var.h, i);
        aj2.u(parcel, 10, wf0Var.i, i);
        aj2.u(parcel, 11, wf0Var.j, i);
        boolean z = wf0Var.k;
        aj2.x(parcel, 12, 4);
        parcel.writeInt(z ? 1 : 0);
        int i5 = wf0Var.l;
        aj2.x(parcel, 13, 4);
        parcel.writeInt(i5);
        boolean z2 = wf0Var.m;
        aj2.x(parcel, 14, 4);
        parcel.writeInt(z2 ? 1 : 0);
        aj2.s(parcel, 15, wf0Var.n);
        aj2.A(parcel, iZ);
    }

    @Override // android.os.Parcelable.Creator
    public final Object createFromParcel(Parcel parcel) {
        double dR = 0.0d;
        boolean zP = false;
        int iV = 0;
        int iV2 = 0;
        int iV3 = 0;
        int iV4 = 0;
        int iV5 = 0;
        int iV6 = 0;
        String strG = null;
        IBinder iBinderU = null;
        LatLng latLng = null;
        dd3 dd3Var = null;
        String strG2 = null;
        String strG3 = null;
        String strG4 = null;
        String strG5 = null;
        ArrayList arrayListH = null;
        String strG6 = null;
        String strG7 = null;
        String strG8 = null;
        String strG9 = null;
        String strG10 = null;
        switch (this.a) {
            case 0:
                int iC = ah2.C(parcel);
                LatLng latLng2 = null;
                LatLng latLng3 = null;
                LatLng latLng4 = null;
                LatLng latLng5 = null;
                LatLngBounds latLngBounds = null;
                while (parcel.dataPosition() < iC) {
                    int i = parcel.readInt();
                    char c = (char) i;
                    if (c == 2) {
                        latLng2 = (LatLng) ah2.f(parcel, i, LatLng.CREATOR);
                    } else if (c == 3) {
                        latLng3 = (LatLng) ah2.f(parcel, i, LatLng.CREATOR);
                    } else if (c == 4) {
                        latLng4 = (LatLng) ah2.f(parcel, i, LatLng.CREATOR);
                    } else if (c == 5) {
                        latLng5 = (LatLng) ah2.f(parcel, i, LatLng.CREATOR);
                    } else if (c != 6) {
                        ah2.z(parcel, i);
                    } else {
                        latLngBounds = (LatLngBounds) ah2.f(parcel, i, LatLngBounds.CREATOR);
                    }
                }
                ah2.m(parcel, iC);
                return new VisibleRegion(latLng2, latLng3, latLng4, latLng5, latLngBounds);
            case 1:
                int iC2 = ah2.C(parcel);
                long jX = -1;
                int iV7 = 0;
                boolean zP2 = false;
                String strG11 = null;
                while (parcel.dataPosition() < iC2) {
                    int i2 = parcel.readInt();
                    char c2 = (char) i2;
                    if (c2 == 1) {
                        strG11 = ah2.g(parcel, i2);
                    } else if (c2 == 2) {
                        iV7 = ah2.v(parcel, i2);
                    } else if (c2 == 3) {
                        jX = ah2.x(parcel, i2);
                    } else if (c2 != 4) {
                        ah2.z(parcel, i2);
                    } else {
                        zP2 = ah2.p(parcel, i2);
                    }
                }
                ah2.m(parcel, iC2);
                return new Feature(strG11, iV7, jX, zP2);
            case 2:
                int iC3 = ah2.C(parcel);
                String strG12 = null;
                String strG13 = null;
                while (parcel.dataPosition() < iC3) {
                    int i3 = parcel.readInt();
                    char c3 = (char) i3;
                    if (c3 == 1) {
                        strG = ah2.g(parcel, i3);
                    } else if (c3 == 2) {
                        strG12 = ah2.g(parcel, i3);
                    } else if (c3 != 3) {
                        ah2.z(parcel, i3);
                    } else {
                        strG13 = ah2.g(parcel, i3);
                    }
                }
                ah2.m(parcel, iC3);
                return new ol2(strG, strG12, strG13);
            case 3:
                int iC4 = ah2.C(parcel);
                int iV8 = 0;
                String strG14 = null;
                while (parcel.dataPosition() < iC4) {
                    int i4 = parcel.readInt();
                    char c4 = (char) i4;
                    if (c4 == 1) {
                        strG10 = ah2.g(parcel, i4);
                    } else if (c4 == 2) {
                        zP = ah2.p(parcel, i4);
                    } else if (c4 == 3) {
                        iV8 = ah2.v(parcel, i4);
                    } else if (c4 != 4) {
                        ah2.z(parcel, i4);
                    } else {
                        strG14 = ah2.g(parcel, i4);
                    }
                }
                ah2.m(parcel, iC4);
                return new xu2(strG10, iV8, strG14, zP);
            case 4:
                int iC5 = ah2.C(parcel);
                int iV9 = 0;
                int iV10 = 0;
                while (parcel.dataPosition() < iC5) {
                    int i5 = parcel.readInt();
                    char c5 = (char) i5;
                    if (c5 == 1) {
                        iV9 = ah2.v(parcel, i5);
                    } else if (c5 == 2) {
                        strG9 = ah2.g(parcel, i5);
                    } else if (c5 == 3) {
                        iV10 = ah2.v(parcel, i5);
                    } else if (c5 != 1000) {
                        ah2.z(parcel, i5);
                    } else {
                        iV6 = ah2.v(parcel, i5);
                    }
                }
                ah2.m(parcel, iC5);
                return new cv2(iV6, iV9, iV10, strG9);
            case 5:
                int iC6 = ah2.C(parcel);
                while (parcel.dataPosition() < iC6) {
                    int i6 = parcel.readInt();
                    char c6 = (char) i6;
                    if (c6 == 2) {
                        strG8 = ah2.g(parcel, i6);
                    } else if (c6 != 3) {
                        ah2.z(parcel, i6);
                    } else {
                        iV5 = ah2.v(parcel, i6);
                    }
                }
                ah2.m(parcel, iC6);
                return new iy2(strG8, iV5);
            case 6:
                int iC7 = ah2.C(parcel);
                double dR2 = 0.0d;
                float fS = 0.0f;
                float fS2 = 0.0f;
                int iV11 = 0;
                int iV12 = 0;
                boolean zP3 = false;
                boolean zP4 = false;
                LatLng latLng6 = null;
                ArrayList arrayListJ = null;
                while (parcel.dataPosition() < iC7) {
                    int i7 = parcel.readInt();
                    switch ((char) i7) {
                        case 2:
                            latLng6 = (LatLng) ah2.f(parcel, i7, LatLng.CREATOR);
                            break;
                        case 3:
                            dR2 = ah2.r(parcel, i7);
                            break;
                        case 4:
                            fS = ah2.s(parcel, i7);
                            break;
                        case 5:
                            iV11 = ah2.v(parcel, i7);
                            break;
                        case 6:
                            iV12 = ah2.v(parcel, i7);
                            break;
                        case 7:
                            fS2 = ah2.s(parcel, i7);
                            break;
                        case '\b':
                            zP3 = ah2.p(parcel, i7);
                            break;
                        case '\t':
                            zP4 = ah2.p(parcel, i7);
                            break;
                        case '\n':
                            arrayListJ = ah2.j(parcel, i7, PatternItem.CREATOR);
                            break;
                        default:
                            ah2.z(parcel, i7);
                            break;
                    }
                }
                ah2.m(parcel, iC7);
                return new CircleOptions(latLng6, dR2, fS, iV11, iV12, fS2, zP3, zP4, arrayListJ);
            case 7:
                int iC8 = ah2.C(parcel);
                String strG15 = null;
                while (parcel.dataPosition() < iC8) {
                    int i8 = parcel.readInt();
                    char c7 = (char) i8;
                    if (c7 == 1) {
                        strG7 = ah2.g(parcel, i8);
                    } else if (c7 != 2) {
                        ah2.z(parcel, i8);
                    } else {
                        strG15 = ah2.g(parcel, i8);
                    }
                }
                ah2.m(parcel, iC8);
                return new tz2(strG7, strG15);
            case 8:
                int iC9 = ah2.C(parcel);
                long jX2 = 0;
                long jX3 = 0;
                boolean zP5 = false;
                Bundle bundleE = null;
                String strG16 = null;
                while (parcel.dataPosition() < iC9) {
                    int i9 = parcel.readInt();
                    char c8 = (char) i9;
                    if (c8 == 1) {
                        jX2 = ah2.x(parcel, i9);
                    } else if (c8 == 2) {
                        jX3 = ah2.x(parcel, i9);
                    } else if (c8 == 3) {
                        zP5 = ah2.p(parcel, i9);
                    } else if (c8 == 7) {
                        bundleE = ah2.e(parcel, i9);
                    } else if (c8 != '\b') {
                        ah2.z(parcel, i9);
                    } else {
                        strG16 = ah2.g(parcel, i9);
                    }
                }
                ah2.m(parcel, iC9);
                return new q43(jX2, jX3, zP5, bundleE, strG16);
            case 9:
                int iC10 = ah2.C(parcel);
                PendingIntent pendingIntent = null;
                ConnectionResult connectionResult = null;
                while (parcel.dataPosition() < iC10) {
                    int i10 = parcel.readInt();
                    char c9 = (char) i10;
                    if (c9 == 1) {
                        iV4 = ah2.v(parcel, i10);
                    } else if (c9 == 2) {
                        strG6 = ah2.g(parcel, i10);
                    } else if (c9 == 3) {
                        pendingIntent = (PendingIntent) ah2.f(parcel, i10, PendingIntent.CREATOR);
                    } else if (c9 != 4) {
                        ah2.z(parcel, i10);
                    } else {
                        connectionResult = (ConnectionResult) ah2.f(parcel, i10, ConnectionResult.CREATOR);
                    }
                }
                ah2.m(parcel, iC10);
                return new Status(iV4, strG6, pendingIntent, connectionResult);
            case 10:
                int iC11 = ah2.C(parcel);
                while (parcel.dataPosition() < iC11) {
                    int i11 = parcel.readInt();
                    if (((char) i11) != 2) {
                        ah2.z(parcel, i11);
                    } else {
                        iV3 = ah2.v(parcel, i11);
                    }
                }
                ah2.m(parcel, iC11);
                return new c83(iV3);
            case 11:
                int iC12 = ah2.C(parcel);
                int iV13 = 1;
                e83 e83Var = null;
                IBinder iBinderU2 = null;
                IBinder iBinderU3 = null;
                PendingIntent pendingIntent2 = null;
                IBinder iBinderU4 = null;
                String strG17 = null;
                while (parcel.dataPosition() < iC12) {
                    int i12 = parcel.readInt();
                    switch ((char) i12) {
                        case 1:
                            iV13 = ah2.v(parcel, i12);
                            break;
                        case 2:
                            e83Var = (e83) ah2.f(parcel, i12, e83.CREATOR);
                            break;
                        case 3:
                            iBinderU2 = ah2.u(parcel, i12);
                            break;
                        case 4:
                            pendingIntent2 = (PendingIntent) ah2.f(parcel, i12, PendingIntent.CREATOR);
                            break;
                        case 5:
                            iBinderU3 = ah2.u(parcel, i12);
                            break;
                        case 6:
                            iBinderU4 = ah2.u(parcel, i12);
                            break;
                        case 7:
                        default:
                            ah2.z(parcel, i12);
                            break;
                        case '\b':
                            strG17 = ah2.g(parcel, i12);
                            break;
                    }
                }
                ah2.m(parcel, iC12);
                return new k83(iV13, e83Var, iBinderU2, iBinderU3, pendingIntent2, iBinderU4, strG17);
            case 12:
                int iC13 = ah2.C(parcel);
                String strG18 = "";
                PendingIntent pendingIntent3 = null;
                while (parcel.dataPosition() < iC13) {
                    int i13 = parcel.readInt();
                    char c10 = (char) i13;
                    if (c10 == 1) {
                        arrayListH = ah2.h(parcel, i13);
                    } else if (c10 == 2) {
                        pendingIntent3 = (PendingIntent) ah2.f(parcel, i13, PendingIntent.CREATOR);
                    } else if (c10 != 3) {
                        ah2.z(parcel, i13);
                    } else {
                        strG18 = ah2.g(parcel, i13);
                    }
                }
                ah2.m(parcel, iC13);
                return new w83(arrayListH, pendingIntent3, strG18);
            case 13:
                int iC14 = ah2.C(parcel);
                int iV14 = 0;
                String strG19 = null;
                String strG20 = null;
                String strG21 = null;
                ArrayList arrayListJ2 = null;
                m73 m73Var = null;
                while (parcel.dataPosition() < iC14) {
                    int i14 = parcel.readInt();
                    char c11 = (char) i14;
                    if (c11 == 1) {
                        iV14 = ah2.v(parcel, i14);
                    } else if (c11 == 3) {
                        strG19 = ah2.g(parcel, i14);
                    } else if (c11 == 4) {
                        strG20 = ah2.g(parcel, i14);
                    } else if (c11 == 6) {
                        strG21 = ah2.g(parcel, i14);
                    } else if (c11 == 7) {
                        m73Var = (m73) ah2.f(parcel, i14, m73.CREATOR);
                    } else if (c11 != '\b') {
                        ah2.z(parcel, i14);
                    } else {
                        arrayListJ2 = ah2.j(parcel, i14, Feature.CREATOR);
                    }
                }
                ah2.m(parcel, iC14);
                return new m73(iV14, strG19, strG20, strG21, arrayListJ2, m73Var);
            case 14:
                int iC15 = ah2.C(parcel);
                int iV15 = 0;
                oh3 oh3Var = null;
                while (parcel.dataPosition() < iC15) {
                    int i15 = parcel.readInt();
                    char c12 = (char) i15;
                    if (c12 == 1) {
                        strG5 = ah2.g(parcel, i15);
                    } else if (c12 == 2) {
                        iV2 = ah2.v(parcel, i15);
                    } else if (c12 == 3) {
                        oh3Var = (oh3) ah2.f(parcel, i15, oh3.CREATOR);
                    } else if (c12 != 4) {
                        ah2.z(parcel, i15);
                    } else {
                        iV15 = ah2.v(parcel, i15);
                    }
                }
                ah2.m(parcel, iC15);
                return new lb3(strG5, iV2, oh3Var, iV15);
            case 15:
                int iC16 = ah2.C(parcel);
                while (parcel.dataPosition() < iC16) {
                    int i16 = parcel.readInt();
                    if (((char) i16) != 15) {
                        ah2.z(parcel, i16);
                    } else {
                        strG4 = ah2.g(parcel, i16);
                    }
                }
                ah2.m(parcel, iC16);
                return new pb3(strG4);
            case 16:
                int iC17 = ah2.C(parcel);
                String strG22 = null;
                while (parcel.dataPosition() < iC17) {
                    int i17 = parcel.readInt();
                    char c13 = (char) i17;
                    if (c13 == 1) {
                        strG3 = ah2.g(parcel, i17);
                    } else if (c13 != 2) {
                        ah2.z(parcel, i17);
                    } else {
                        strG22 = ah2.g(parcel, i17);
                    }
                }
                ah2.m(parcel, iC17);
                return new FeatureLayerOptions(strG3, strG22);
            case 17:
                int iC18 = ah2.C(parcel);
                DeviceOrientationRequest deviceOrientationRequest = dd3.e;
                List listJ = dd3.d;
                while (parcel.dataPosition() < iC18) {
                    int i18 = parcel.readInt();
                    char c14 = (char) i18;
                    if (c14 == 1) {
                        deviceOrientationRequest = (DeviceOrientationRequest) ah2.f(parcel, i18, DeviceOrientationRequest.CREATOR);
                    } else if (c14 == 2) {
                        listJ = ah2.j(parcel, i18, un.CREATOR);
                    } else if (c14 != 3) {
                        ah2.z(parcel, i18);
                    } else {
                        strG2 = ah2.g(parcel, i18);
                    }
                }
                ah2.m(parcel, iC18);
                return new dd3(deviceOrientationRequest, listJ, strG2);
            case 18:
                int iC19 = ah2.C(parcel);
                WorkSource workSource = new WorkSource();
                long jX4 = Long.MAX_VALUE;
                long jX5 = Long.MAX_VALUE;
                int iV16 = 102;
                int iV17 = 0;
                boolean zP6 = false;
                int iV18 = 0;
                m73 m73Var2 = null;
                while (parcel.dataPosition() < iC19) {
                    int i19 = parcel.readInt();
                    switch ((char) i19) {
                        case 1:
                            jX4 = ah2.x(parcel, i19);
                            break;
                        case 2:
                            iV17 = ah2.v(parcel, i19);
                            break;
                        case 3:
                            iV16 = ah2.v(parcel, i19);
                            break;
                        case 4:
                            jX5 = ah2.x(parcel, i19);
                            break;
                        case 5:
                            zP6 = ah2.p(parcel, i19);
                            break;
                        case 6:
                            workSource = (WorkSource) ah2.f(parcel, i19, WorkSource.CREATOR);
                            break;
                        case 7:
                            iV18 = ah2.v(parcel, i19);
                            break;
                        case '\b':
                        default:
                            ah2.z(parcel, i19);
                            break;
                        case '\t':
                            m73Var2 = (m73) ah2.f(parcel, i19, m73.CREATOR);
                            break;
                    }
                }
                ah2.m(parcel, iC19);
                return new CurrentLocationRequest(jX4, iV17, iV16, jX5, zP6, iV18, workSource, m73Var2);
            case 19:
                int iC20 = ah2.C(parcel);
                int iV19 = 1;
                IBinder iBinderU5 = null;
                IBinder iBinderU6 = null;
                while (parcel.dataPosition() < iC20) {
                    int i20 = parcel.readInt();
                    char c15 = (char) i20;
                    if (c15 == 1) {
                        iV19 = ah2.v(parcel, i20);
                    } else if (c15 == 2) {
                        dd3Var = (dd3) ah2.f(parcel, i20, dd3.CREATOR);
                    } else if (c15 == 3) {
                        iBinderU5 = ah2.u(parcel, i20);
                    } else if (c15 != 4) {
                        ah2.z(parcel, i20);
                    } else {
                        iBinderU6 = ah2.u(parcel, i20);
                    }
                }
                ah2.m(parcel, iC20);
                return new ff3(iV19, dd3Var, iBinderU5, iBinderU6);
            case 20:
                int iC21 = ah2.C(parcel);
                boolean zP7 = false;
                boolean zP8 = false;
                int iV20 = 0;
                sm1 sm1Var = null;
                int[] iArr = null;
                int[] iArr2 = null;
                while (parcel.dataPosition() < iC21) {
                    int i21 = parcel.readInt();
                    switch ((char) i21) {
                        case 1:
                            sm1Var = (sm1) ah2.f(parcel, i21, sm1.CREATOR);
                            break;
                        case 2:
                            zP7 = ah2.p(parcel, i21);
                            break;
                        case 3:
                            zP8 = ah2.p(parcel, i21);
                            break;
                        case 4:
                            int iY = ah2.y(parcel, i21);
                            int iDataPosition = parcel.dataPosition();
                            if (iY != 0) {
                                int[] iArrCreateIntArray = parcel.createIntArray();
                                parcel.setDataPosition(iDataPosition + iY);
                                iArr = iArrCreateIntArray;
                            } else {
                                iArr = null;
                            }
                            break;
                        case 5:
                            iV20 = ah2.v(parcel, i21);
                            break;
                        case 6:
                            int iY2 = ah2.y(parcel, i21);
                            int iDataPosition2 = parcel.dataPosition();
                            if (iY2 != 0) {
                                int[] iArrCreateIntArray2 = parcel.createIntArray();
                                parcel.setDataPosition(iDataPosition2 + iY2);
                                iArr2 = iArrCreateIntArray2;
                            } else {
                                iArr2 = null;
                            }
                            break;
                        default:
                            ah2.z(parcel, i21);
                            break;
                    }
                }
                ah2.m(parcel, iC21);
                return new ar(sm1Var, zP7, zP8, iArr, iV20, iArr2);
            case 21:
                int iC22 = ah2.C(parcel);
                Bundle bundle = new Bundle();
                Scope[] scopeArr = wf0.o;
                Feature[] featureArr = wf0.p;
                Feature[] featureArr2 = featureArr;
                int iV21 = 0;
                int iV22 = 0;
                int iV23 = 0;
                boolean zP9 = false;
                int iV24 = 0;
                boolean zP10 = false;
                String strG23 = null;
                IBinder iBinderU7 = null;
                Account account = null;
                String strG24 = null;
                while (parcel.dataPosition() < iC22) {
                    int i22 = parcel.readInt();
                    switch ((char) i22) {
                        case 1:
                            iV21 = ah2.v(parcel, i22);
                            break;
                        case 2:
                            iV22 = ah2.v(parcel, i22);
                            break;
                        case 3:
                            iV23 = ah2.v(parcel, i22);
                            break;
                        case 4:
                            strG23 = ah2.g(parcel, i22);
                            break;
                        case 5:
                            iBinderU7 = ah2.u(parcel, i22);
                            break;
                        case 6:
                            scopeArr = (Scope[]) ah2.i(parcel, i22, Scope.CREATOR);
                            break;
                        case 7:
                            bundle = ah2.e(parcel, i22);
                            break;
                        case '\b':
                            account = (Account) ah2.f(parcel, i22, Account.CREATOR);
                            break;
                        case '\t':
                        default:
                            ah2.z(parcel, i22);
                            break;
                        case '\n':
                            featureArr = (Feature[]) ah2.i(parcel, i22, Feature.CREATOR);
                            break;
                        case 11:
                            featureArr2 = (Feature[]) ah2.i(parcel, i22, Feature.CREATOR);
                            break;
                        case '\f':
                            zP9 = ah2.p(parcel, i22);
                            break;
                        case '\r':
                            iV24 = ah2.v(parcel, i22);
                            break;
                        case 14:
                            zP10 = ah2.p(parcel, i22);
                            break;
                        case 15:
                            strG24 = ah2.g(parcel, i22);
                            break;
                    }
                }
                ah2.m(parcel, iC22);
                return new wf0(iV21, iV22, iV23, strG23, iBinderU7, scopeArr, bundle, account, featureArr, featureArr2, zP9, iV24, zP10, strG24);
            case 22:
                int iC23 = ah2.C(parcel);
                float fS3 = 0.0f;
                float fS4 = 0.0f;
                float fS5 = 0.0f;
                float fS6 = 0.0f;
                long jX6 = 0;
                byte bQ = 0;
                while (true) {
                    float[] fArr = null;
                    while (true) {
                        if (parcel.dataPosition() >= iC23) {
                            ah2.m(parcel, iC23);
                            return new DeviceOrientation(fArr, fS3, fS4, jX6, bQ, fS5, fS6);
                        }
                        int i23 = parcel.readInt();
                        char c16 = (char) i23;
                        if (c16 == 1) {
                            int iY3 = ah2.y(parcel, i23);
                            int iDataPosition3 = parcel.dataPosition();
                            if (iY3 == 0) {
                            }
                            float[] fArrCreateFloatArray = parcel.createFloatArray();
                            parcel.setDataPosition(iDataPosition3 + iY3);
                            fArr = fArrCreateFloatArray;
                            break;
                        } else {
                            switch (c16) {
                                case 4:
                                    fS3 = ah2.s(parcel, i23);
                                    break;
                                case 5:
                                    fS4 = ah2.s(parcel, i23);
                                    break;
                                case 6:
                                    jX6 = ah2.x(parcel, i23);
                                    break;
                                case 7:
                                    bQ = ah2.q(parcel, i23);
                                    break;
                                case '\b':
                                    fS5 = ah2.s(parcel, i23);
                                    break;
                                case '\t':
                                    fS6 = ah2.s(parcel, i23);
                                    break;
                                default:
                                    ah2.z(parcel, i23);
                                    break;
                            }
                        }
                    }
                }
                break;
            case 23:
                int iC24 = ah2.C(parcel);
                double dR3 = 0.0d;
                while (parcel.dataPosition() < iC24) {
                    int i24 = parcel.readInt();
                    char c17 = (char) i24;
                    if (c17 == 2) {
                        dR = ah2.r(parcel, i24);
                    } else if (c17 != 3) {
                        ah2.z(parcel, i24);
                    } else {
                        dR3 = ah2.r(parcel, i24);
                    }
                }
                ah2.m(parcel, iC24);
                return new LatLng(dR, dR3);
            case 24:
                int iC25 = ah2.C(parcel);
                long jX7 = 0;
                long jX8 = 0;
                int iV25 = 0;
                int iV26 = 0;
                boolean zP11 = false;
                int iV27 = 0;
                boolean zP12 = false;
                boolean zP13 = false;
                int iV28 = 0;
                int iV29 = 0;
                int iV30 = 0;
                Bundle bundleE2 = null;
                ArrayList arrayListH2 = null;
                String strG25 = null;
                pb3 pb3Var = null;
                Location location = null;
                String strG26 = null;
                Bundle bundleE3 = null;
                Bundle bundleE4 = null;
                ArrayList arrayListH3 = null;
                String strG27 = null;
                String strG28 = null;
                tz2 tz2Var = null;
                String strG29 = null;
                ArrayList arrayListH4 = null;
                String strG30 = null;
                while (parcel.dataPosition() < iC25) {
                    int i25 = parcel.readInt();
                    switch ((char) i25) {
                        case 1:
                            iV25 = ah2.v(parcel, i25);
                            break;
                        case 2:
                            jX7 = ah2.x(parcel, i25);
                            break;
                        case 3:
                            bundleE2 = ah2.e(parcel, i25);
                            break;
                        case 4:
                            iV26 = ah2.v(parcel, i25);
                            break;
                        case 5:
                            arrayListH2 = ah2.h(parcel, i25);
                            break;
                        case 6:
                            zP11 = ah2.p(parcel, i25);
                            break;
                        case 7:
                            iV27 = ah2.v(parcel, i25);
                            break;
                        case '\b':
                            zP12 = ah2.p(parcel, i25);
                            break;
                        case '\t':
                            strG25 = ah2.g(parcel, i25);
                            break;
                        case '\n':
                            pb3Var = (pb3) ah2.f(parcel, i25, pb3.CREATOR);
                            break;
                        case 11:
                            location = (Location) ah2.f(parcel, i25, Location.CREATOR);
                            break;
                        case '\f':
                            strG26 = ah2.g(parcel, i25);
                            break;
                        case '\r':
                            bundleE3 = ah2.e(parcel, i25);
                            break;
                        case 14:
                            bundleE4 = ah2.e(parcel, i25);
                            break;
                        case 15:
                            arrayListH3 = ah2.h(parcel, i25);
                            break;
                        case 16:
                            strG27 = ah2.g(parcel, i25);
                            break;
                        case 17:
                            strG28 = ah2.g(parcel, i25);
                            break;
                        case 18:
                            zP13 = ah2.p(parcel, i25);
                            break;
                        case 19:
                            tz2Var = (tz2) ah2.f(parcel, i25, tz2.CREATOR);
                            break;
                        case 20:
                            iV28 = ah2.v(parcel, i25);
                            break;
                        case 21:
                            strG29 = ah2.g(parcel, i25);
                            break;
                        case 22:
                            arrayListH4 = ah2.h(parcel, i25);
                            break;
                        case 23:
                            iV29 = ah2.v(parcel, i25);
                            break;
                        case 24:
                            strG30 = ah2.g(parcel, i25);
                            break;
                        case 25:
                            iV30 = ah2.v(parcel, i25);
                            break;
                        case 26:
                            jX8 = ah2.x(parcel, i25);
                            break;
                        default:
                            ah2.z(parcel, i25);
                            break;
                    }
                }
                ah2.m(parcel, iC25);
                return new oh3(iV25, jX7, bundleE2, iV26, arrayListH2, zP11, iV27, zP12, strG25, pb3Var, location, strG26, bundleE3, bundleE4, arrayListH3, strG27, strG28, zP13, tz2Var, iV28, strG29, arrayListH4, iV29, strG30, iV30, jX8);
            case 25:
                int iC26 = ah2.C(parcel);
                float fS7 = 1.0f;
                float fS8 = 0.5f;
                float fS9 = 0.0f;
                float fS10 = 0.0f;
                float fS11 = 0.0f;
                float fS12 = 0.0f;
                float fS13 = 0.0f;
                float fS14 = 0.0f;
                boolean zP14 = false;
                boolean zP15 = false;
                boolean zP16 = false;
                int iV31 = 0;
                int iV32 = 0;
                LatLng latLng7 = null;
                String strG31 = null;
                String strG32 = null;
                IBinder iBinderU8 = null;
                IBinder iBinderU9 = null;
                String strG33 = null;
                while (parcel.dataPosition() < iC26) {
                    int i26 = parcel.readInt();
                    switch ((char) i26) {
                        case 2:
                            latLng7 = (LatLng) ah2.f(parcel, i26, LatLng.CREATOR);
                            break;
                        case 3:
                            strG31 = ah2.g(parcel, i26);
                            break;
                        case 4:
                            strG32 = ah2.g(parcel, i26);
                            break;
                        case 5:
                            iBinderU8 = ah2.u(parcel, i26);
                            break;
                        case 6:
                            fS9 = ah2.s(parcel, i26);
                            break;
                        case 7:
                            fS10 = ah2.s(parcel, i26);
                            break;
                        case '\b':
                            zP14 = ah2.p(parcel, i26);
                            break;
                        case '\t':
                            zP15 = ah2.p(parcel, i26);
                            break;
                        case '\n':
                            zP16 = ah2.p(parcel, i26);
                            break;
                        case 11:
                            fS11 = ah2.s(parcel, i26);
                            break;
                        case '\f':
                            fS8 = ah2.s(parcel, i26);
                            break;
                        case '\r':
                            fS12 = ah2.s(parcel, i26);
                            break;
                        case 14:
                            fS7 = ah2.s(parcel, i26);
                            break;
                        case 15:
                            fS13 = ah2.s(parcel, i26);
                            break;
                        case 16:
                        default:
                            ah2.z(parcel, i26);
                            break;
                        case 17:
                            iV31 = ah2.v(parcel, i26);
                            break;
                        case 18:
                            iBinderU9 = ah2.u(parcel, i26);
                            break;
                        case 19:
                            iV32 = ah2.v(parcel, i26);
                            break;
                        case 20:
                            strG33 = ah2.g(parcel, i26);
                            break;
                        case 21:
                            fS14 = ah2.s(parcel, i26);
                            break;
                    }
                }
                ah2.m(parcel, iC26);
                return new MarkerOptions(latLng7, strG31, strG32, iBinderU8, fS9, fS10, zP14, zP15, zP16, fS11, fS8, fS12, fS7, fS13, iV31, iBinderU9, iV32, strG33, fS14);
            case 26:
                int iC27 = ah2.C(parcel);
                String strG34 = null;
                String strG35 = null;
                while (parcel.dataPosition() < iC27) {
                    int i27 = parcel.readInt();
                    char c18 = (char) i27;
                    if (c18 == 2) {
                        latLng = (LatLng) ah2.f(parcel, i27, LatLng.CREATOR);
                    } else if (c18 == 3) {
                        strG34 = ah2.g(parcel, i27);
                    } else if (c18 != 4) {
                        ah2.z(parcel, i27);
                    } else {
                        strG35 = ah2.g(parcel, i27);
                    }
                }
                ah2.m(parcel, iC27);
                return new PointOfInterest(latLng, strG34, strG35);
            case 27:
                int iC28 = ah2.C(parcel);
                long jX9 = 0;
                int iV33 = 0;
                int iV34 = 0;
                String strG36 = null;
                while (parcel.dataPosition() < iC28) {
                    int i28 = parcel.readInt();
                    char c19 = (char) i28;
                    if (c19 == 1) {
                        iV33 = ah2.v(parcel, i28);
                    } else if (c19 == 2) {
                        iV34 = ah2.v(parcel, i28);
                    } else if (c19 == 3) {
                        strG36 = ah2.g(parcel, i28);
                    } else if (c19 != 4) {
                        ah2.z(parcel, i28);
                    } else {
                        jX9 = ah2.x(parcel, i28);
                    }
                }
                ah2.m(parcel, iC28);
                return new ul3(iV33, iV34, jX9, strG36);
            case 28:
                int iC29 = ah2.C(parcel);
                while (parcel.dataPosition() < iC29) {
                    int i29 = parcel.readInt();
                    if (((char) i29) != 2) {
                        ah2.z(parcel, i29);
                    } else {
                        iBinderU = ah2.u(parcel, i29);
                    }
                }
                ah2.m(parcel, iC29);
                return new StampStyle(iBinderU);
            default:
                int iC30 = ah2.C(parcel);
                while (parcel.dataPosition() < iC30) {
                    int i30 = parcel.readInt();
                    if (((char) i30) != 2) {
                        ah2.z(parcel, i30);
                    } else {
                        iV = ah2.v(parcel, i30);
                    }
                }
                ah2.m(parcel, iC30);
                return new sm3(iV);
        }
    }

    @Override // android.os.Parcelable.Creator
    public final /* synthetic */ Object[] newArray(int i) {
        switch (this.a) {
            case 0:
                return new VisibleRegion[i];
            case 1:
                return new Feature[i];
            case 2:
                return new ol2[i];
            case 3:
                return new xu2[i];
            case 4:
                return new cv2[i];
            case 5:
                return new iy2[i];
            case 6:
                return new CircleOptions[i];
            case 7:
                return new tz2[i];
            case 8:
                return new q43[i];
            case 9:
                return new Status[i];
            case 10:
                return new c83[i];
            case 11:
                return new k83[i];
            case 12:
                return new w83[i];
            case 13:
                return new m73[i];
            case 14:
                return new lb3[i];
            case 15:
                return new pb3[i];
            case 16:
                return new FeatureLayerOptions[i];
            case 17:
                return new dd3[i];
            case 18:
                return new CurrentLocationRequest[i];
            case 19:
                return new ff3[i];
            case 20:
                return new ar[i];
            case 21:
                return new wf0[i];
            case 22:
                return new DeviceOrientation[i];
            case 23:
                return new LatLng[i];
            case 24:
                return new oh3[i];
            case 25:
                return new MarkerOptions[i];
            case 26:
                return new PointOfInterest[i];
            case 27:
                return new ul3[i];
            case 28:
                return new StampStyle[i];
            default:
                return new sm3[i];
        }
    }
}
