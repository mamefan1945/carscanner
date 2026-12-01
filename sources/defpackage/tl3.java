package defpackage;

import android.content.Intent;
import android.media.MediaDescription;
import android.os.IBinder;
import android.os.Parcel;
import android.os.Parcelable;
import android.support.v4.media.MediaDescriptionCompat;
import android.support.v4.media.session.ParcelableVolumeInfo;
import androidx.fragment.app.a0;
import androidx.fragment.app.b;
import com.google.android.gms.common.ConnectionResult;
import com.google.android.gms.common.api.Status;
import com.google.android.gms.location.LocationAvailability;
import com.google.android.gms.location.LocationSettingsResult;
import com.google.android.gms.location.LocationSettingsStates;
import com.google.android.gms.maps.model.CameraPosition;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.PatternItem;
import com.google.android.gms.maps.model.PolygonOptions;
import com.google.android.gms.maps.model.StampStyle;
import com.google.android.gms.maps.model.StrokeStyle;
import com.google.android.gms.maps.model.StyleSpan;
import com.google.android.gms.maps.model.Tile;
import com.google.android.gms.maps.model.TileOverlayOptions;
import com.google.android.material.datepicker.DateValidatorPointBackward;
import java.util.ArrayList;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tl3 implements Parcelable.Creator {
    public final /* synthetic */ byte a;

    public /* synthetic */ tl3(byte b) {
        this.a = b;
    }

    @Override // android.os.Parcelable.Creator
    public final Object createFromParcel(Parcel parcel) {
        byte b = this.a;
        float fS = qf.HUE_RED;
        int iV = 0;
        Status status = null;
        StrokeStyle strokeStyle = null;
        LatLng latLng = null;
        el2 el2Var = null;
        Intent intent = null;
        String strG = null;
        switch (b) {
            case 0:
                int iC = ah2.C(parcel);
                ArrayList arrayList = new ArrayList();
                float fS2 = 0.0f;
                float fS3 = 0.0f;
                int iV2 = 0;
                int iV3 = 0;
                boolean zP = false;
                boolean zP2 = false;
                boolean zP3 = false;
                int iV4 = 0;
                ArrayList arrayListJ = null;
                ArrayList arrayListJ2 = null;
                while (parcel.dataPosition() < iC) {
                    int i = parcel.readInt();
                    switch ((char) i) {
                        case 2:
                            arrayListJ = ah2.j(parcel, i, LatLng.CREATOR);
                            break;
                        case 3:
                            ClassLoader classLoader = tl3.class.getClassLoader();
                            int iY = ah2.y(parcel, i);
                            int iDataPosition = parcel.dataPosition();
                            if (iY != 0) {
                                parcel.readList(arrayList, classLoader);
                                parcel.setDataPosition(iDataPosition + iY);
                            }
                            break;
                        case 4:
                            fS2 = ah2.s(parcel, i);
                            break;
                        case 5:
                            iV2 = ah2.v(parcel, i);
                            break;
                        case 6:
                            iV3 = ah2.v(parcel, i);
                            break;
                        case 7:
                            fS3 = ah2.s(parcel, i);
                            break;
                        case '\b':
                            zP = ah2.p(parcel, i);
                            break;
                        case '\t':
                            zP2 = ah2.p(parcel, i);
                            break;
                        case '\n':
                            zP3 = ah2.p(parcel, i);
                            break;
                        case 11:
                            iV4 = ah2.v(parcel, i);
                            break;
                        case '\f':
                            arrayListJ2 = ah2.j(parcel, i, PatternItem.CREATOR);
                            break;
                        default:
                            ah2.z(parcel, i);
                            break;
                    }
                }
                ah2.m(parcel, iC);
                return new PolygonOptions(arrayListJ, arrayList, fS2, iV2, iV3, fS3, zP, zP2, zP3, iV4, arrayListJ2);
            case 1:
                parcel.getClass();
                return new d3(parcel.readInt(), parcel.readInt() != 0 ? (Intent) Intent.CREATOR.createFromParcel(parcel) : null);
            case 2:
                return new b(parcel);
            case 3:
                be beVar = new be();
                beVar.i = p11.ACTION_MASK;
                beVar.k = -2;
                beVar.l = -2;
                beVar.m = -2;
                beVar.t = Boolean.TRUE;
                beVar.a = parcel.readInt();
                beVar.b = (Integer) parcel.readSerializable();
                beVar.c = (Integer) parcel.readSerializable();
                beVar.d = (Integer) parcel.readSerializable();
                beVar.e = (Integer) parcel.readSerializable();
                beVar.f = (Integer) parcel.readSerializable();
                beVar.g = (Integer) parcel.readSerializable();
                beVar.h = (Integer) parcel.readSerializable();
                beVar.i = parcel.readInt();
                beVar.j = parcel.readString();
                beVar.k = parcel.readInt();
                beVar.l = parcel.readInt();
                beVar.m = parcel.readInt();
                beVar.o = parcel.readString();
                beVar.p = parcel.readString();
                beVar.q = parcel.readInt();
                beVar.s = (Integer) parcel.readSerializable();
                beVar.u = (Integer) parcel.readSerializable();
                beVar.v = (Integer) parcel.readSerializable();
                beVar.w = (Integer) parcel.readSerializable();
                beVar.x = (Integer) parcel.readSerializable();
                beVar.y = (Integer) parcel.readSerializable();
                beVar.z = (Integer) parcel.readSerializable();
                beVar.C = (Integer) parcel.readSerializable();
                beVar.A = (Integer) parcel.readSerializable();
                beVar.B = (Integer) parcel.readSerializable();
                beVar.t = (Boolean) parcel.readSerializable();
                beVar.n = (Locale) parcel.readSerializable();
                beVar.D = (Boolean) parcel.readSerializable();
                return beVar;
            case 4:
                return new DateValidatorPointBackward(parcel.readLong());
            case 5:
                yc0 yc0Var = new yc0();
                yc0Var.a = parcel.readString();
                yc0Var.b = parcel.readInt();
                return yc0Var;
            case 6:
                return new a0(parcel);
            case 7:
                fs0 fs0Var = new fs0();
                fs0Var.a = parcel.readInt();
                fs0Var.b = parcel.readInt();
                fs0Var.c = parcel.readInt() == 1;
                return fs0Var;
            case 8:
                return MediaDescriptionCompat.fromMediaDescription(MediaDescription.CREATOR.createFromParcel(parcel));
            case 9:
                return j11.e(parcel.readInt(), parcel.readInt());
            case 10:
                d61 d61Var = new d61(parcel);
                d61Var.scrollPosition = parcel.readInt();
                return d61Var;
            case 11:
                return new ParcelableVolumeInfo(parcel);
            case 12:
                ti1 ti1Var = new ti1();
                ti1Var.c = (Long) parcel.readValue(Long.class.getClassLoader());
                ti1Var.d = (Long) parcel.readValue(Long.class.getClassLoader());
                return ti1Var;
            case 13:
                return new vl1(parcel);
            case 14:
                ox1 ox1Var = new ox1();
                ox1Var.a = parcel.readInt();
                ox1Var.b = parcel.readInt();
                ox1Var.d = parcel.readInt() == 1;
                int i2 = parcel.readInt();
                if (i2 > 0) {
                    int[] iArr = new int[i2];
                    ox1Var.c = iArr;
                    parcel.readIntArray(iArr);
                }
                return ox1Var;
            case 15:
                return new g02(parcel);
            case 16:
                int iC2 = ah2.C(parcel);
                while (parcel.dataPosition() < iC2) {
                    int i3 = parcel.readInt();
                    char c = (char) i3;
                    if (c == 1) {
                        iV = ah2.v(parcel, i3);
                    } else if (c != 2) {
                        ah2.z(parcel, i3);
                    } else {
                        strG = ah2.g(parcel, i3);
                    }
                }
                ah2.m(parcel, iC2);
                return new un(iV, strG);
            case 17:
                int iC3 = ah2.C(parcel);
                int iV5 = 0;
                while (parcel.dataPosition() < iC3) {
                    int i4 = parcel.readInt();
                    char c2 = (char) i4;
                    if (c2 == 1) {
                        iV = ah2.v(parcel, i4);
                    } else if (c2 == 2) {
                        iV5 = ah2.v(parcel, i4);
                    } else if (c2 != 3) {
                        ah2.z(parcel, i4);
                    } else {
                        intent = (Intent) ah2.f(parcel, i4, Intent.CREATOR);
                    }
                }
                ah2.m(parcel, iC3);
                return new dj2(iV, iV5, intent);
            case 18:
                int iC4 = ah2.C(parcel);
                long jX = 0;
                int iV6 = 0;
                int iV7 = 0;
                boolean zP4 = false;
                String strG2 = null;
                while (parcel.dataPosition() < iC4) {
                    int i5 = parcel.readInt();
                    char c3 = (char) i5;
                    if (c3 == 1) {
                        iV6 = ah2.v(parcel, i5);
                    } else if (c3 == 2) {
                        strG2 = ah2.g(parcel, i5);
                    } else if (c3 == 3) {
                        jX = ah2.x(parcel, i5);
                    } else if (c3 == 4) {
                        iV7 = ah2.v(parcel, i5);
                    } else if (c3 != 5) {
                        ah2.z(parcel, i5);
                    } else {
                        zP4 = ah2.p(parcel, i5);
                    }
                }
                ah2.m(parcel, iC4);
                return new hj2(iV6, strG2, jX, iV7, zP4);
            case 19:
                int iC5 = ah2.C(parcel);
                while (parcel.dataPosition() < iC5) {
                    int i6 = parcel.readInt();
                    char c4 = (char) i6;
                    if (c4 == 1) {
                        iV = ah2.v(parcel, i6);
                    } else if (c4 != 2) {
                        ah2.z(parcel, i6);
                    } else {
                        el2Var = (el2) ah2.f(parcel, i6, el2.CREATOR);
                    }
                }
                ah2.m(parcel, iC5);
                return new pk2(iV, el2Var);
            case 20:
                int iC6 = ah2.C(parcel);
                int iV8 = -1;
                long jX2 = 0;
                long jX3 = 0;
                int iV9 = 0;
                int iV10 = 0;
                int iV11 = 0;
                int iV12 = 0;
                String strG3 = null;
                String strG4 = null;
                while (parcel.dataPosition() < iC6) {
                    int i7 = parcel.readInt();
                    switch ((char) i7) {
                        case 1:
                            iV9 = ah2.v(parcel, i7);
                            break;
                        case 2:
                            iV10 = ah2.v(parcel, i7);
                            break;
                        case 3:
                            iV11 = ah2.v(parcel, i7);
                            break;
                        case 4:
                            jX2 = ah2.x(parcel, i7);
                            break;
                        case 5:
                            jX3 = ah2.x(parcel, i7);
                            break;
                        case 6:
                            strG3 = ah2.g(parcel, i7);
                            break;
                        case 7:
                            strG4 = ah2.g(parcel, i7);
                            break;
                        case '\b':
                            iV12 = ah2.v(parcel, i7);
                            break;
                        case '\t':
                            iV8 = ah2.v(parcel, i7);
                            break;
                        default:
                            ah2.z(parcel, i7);
                            break;
                    }
                }
                ah2.m(parcel, iC6);
                return new q01(iV9, iV10, iV11, jX2, jX3, strG3, strG4, iV12, iV8);
            case 21:
                int iC7 = ah2.C(parcel);
                int iV13 = 0;
                boolean zP5 = false;
                boolean zP6 = false;
                IBinder iBinderU = null;
                ConnectionResult connectionResult = null;
                while (parcel.dataPosition() < iC7) {
                    int i8 = parcel.readInt();
                    char c5 = (char) i8;
                    if (c5 == 1) {
                        iV13 = ah2.v(parcel, i8);
                    } else if (c5 == 2) {
                        iBinderU = ah2.u(parcel, i8);
                    } else if (c5 == 3) {
                        connectionResult = (ConnectionResult) ah2.f(parcel, i8, ConnectionResult.CREATOR);
                    } else if (c5 == 4) {
                        zP5 = ah2.p(parcel, i8);
                    } else if (c5 != 5) {
                        ah2.z(parcel, i8);
                    } else {
                        zP6 = ah2.p(parcel, i8);
                    }
                }
                ah2.m(parcel, iC7);
                return new fl2(iV13, iBinderU, connectionResult, zP5, zP6);
            case 22:
                int iC8 = ah2.C(parcel);
                float fS4 = 0.0f;
                float fS5 = 0.0f;
                while (parcel.dataPosition() < iC8) {
                    int i9 = parcel.readInt();
                    char c6 = (char) i9;
                    if (c6 == 2) {
                        latLng = (LatLng) ah2.f(parcel, i9, LatLng.CREATOR);
                    } else if (c6 == 3) {
                        fS = ah2.s(parcel, i9);
                    } else if (c6 == 4) {
                        fS4 = ah2.s(parcel, i9);
                    } else if (c6 != 5) {
                        ah2.z(parcel, i9);
                    } else {
                        fS5 = ah2.s(parcel, i9);
                    }
                }
                ah2.m(parcel, iC8);
                return new CameraPosition(latLng, fS, fS4, fS5);
            case 23:
                int iC9 = ah2.C(parcel);
                int iV14 = 1000;
                long jX4 = 0;
                int iV15 = 1;
                int iV16 = 1;
                jo2[] jo2VarArr = null;
                while (parcel.dataPosition() < iC9) {
                    int i10 = parcel.readInt();
                    switch ((char) i10) {
                        case 1:
                            iV15 = ah2.v(parcel, i10);
                            break;
                        case 2:
                            iV16 = ah2.v(parcel, i10);
                            break;
                        case 3:
                            jX4 = ah2.x(parcel, i10);
                            break;
                        case 4:
                            iV14 = ah2.v(parcel, i10);
                            break;
                        case 5:
                            jo2VarArr = (jo2[]) ah2.i(parcel, i10, jo2.CREATOR);
                            break;
                        case 6:
                            ah2.p(parcel, i10);
                            break;
                        default:
                            ah2.z(parcel, i10);
                            break;
                    }
                }
                ah2.m(parcel, iC9);
                return new LocationAvailability(iV14, iV15, iV16, jX4, jo2VarArr);
            case 24:
                int iC10 = ah2.C(parcel);
                float fS6 = 0.0f;
                int iV17 = 0;
                int iV18 = 0;
                boolean zP7 = false;
                StampStyle stampStyle = null;
                while (parcel.dataPosition() < iC10) {
                    int i11 = parcel.readInt();
                    char c7 = (char) i11;
                    if (c7 == 2) {
                        fS6 = ah2.s(parcel, i11);
                    } else if (c7 == 3) {
                        iV17 = ah2.v(parcel, i11);
                    } else if (c7 == 4) {
                        iV18 = ah2.v(parcel, i11);
                    } else if (c7 == 5) {
                        zP7 = ah2.p(parcel, i11);
                    } else if (c7 != 6) {
                        ah2.z(parcel, i11);
                    } else {
                        stampStyle = (StampStyle) ah2.f(parcel, i11, StampStyle.CREATOR);
                    }
                }
                ah2.m(parcel, iC10);
                return new StrokeStyle(fS6, iV17, iV18, zP7, stampStyle);
            case 25:
                int iC11 = ah2.C(parcel);
                double dR = 0.0d;
                while (parcel.dataPosition() < iC11) {
                    int i12 = parcel.readInt();
                    char c8 = (char) i12;
                    if (c8 == 2) {
                        strokeStyle = (StrokeStyle) ah2.f(parcel, i12, StrokeStyle.CREATOR);
                    } else if (c8 != 3) {
                        ah2.z(parcel, i12);
                    } else {
                        dR = ah2.r(parcel, i12);
                    }
                }
                ah2.m(parcel, iC11);
                return new StyleSpan(strokeStyle, dR);
            case 26:
                int iC12 = ah2.C(parcel);
                int iV19 = 0;
                boolean zP8 = false;
                boolean zP9 = false;
                int iV20 = 0;
                int iV21 = 0;
                while (parcel.dataPosition() < iC12) {
                    int i13 = parcel.readInt();
                    char c9 = (char) i13;
                    if (c9 == 1) {
                        iV19 = ah2.v(parcel, i13);
                    } else if (c9 == 2) {
                        zP8 = ah2.p(parcel, i13);
                    } else if (c9 == 3) {
                        zP9 = ah2.p(parcel, i13);
                    } else if (c9 == 4) {
                        iV20 = ah2.v(parcel, i13);
                    } else if (c9 != 5) {
                        ah2.z(parcel, i13);
                    } else {
                        iV21 = ah2.v(parcel, i13);
                    }
                }
                ah2.m(parcel, iC12);
                return new sm1(iV19, zP8, zP9, iV20, iV21);
            case 27:
                int iC13 = ah2.C(parcel);
                int iV22 = 0;
                while (true) {
                    byte[] bArr = null;
                    while (true) {
                        if (parcel.dataPosition() >= iC13) {
                            ah2.m(parcel, iC13);
                            return new Tile(iV, iV22, bArr);
                        }
                        int i14 = parcel.readInt();
                        char c10 = (char) i14;
                        if (c10 == 2) {
                            iV = ah2.v(parcel, i14);
                        } else if (c10 == 3) {
                            iV22 = ah2.v(parcel, i14);
                        } else if (c10 != 4) {
                            ah2.z(parcel, i14);
                        } else {
                            int iY2 = ah2.y(parcel, i14);
                            int iDataPosition2 = parcel.dataPosition();
                            if (iY2 == 0) {
                            }
                            byte[] bArrCreateByteArray = parcel.createByteArray();
                            parcel.setDataPosition(iDataPosition2 + iY2);
                            bArr = bArrCreateByteArray;
                        }
                        break;
                    }
                }
                break;
            case 28:
                int iC14 = ah2.C(parcel);
                LocationSettingsStates locationSettingsStates = null;
                while (parcel.dataPosition() < iC14) {
                    int i15 = parcel.readInt();
                    char c11 = (char) i15;
                    if (c11 == 1) {
                        status = (Status) ah2.f(parcel, i15, Status.CREATOR);
                    } else if (c11 != 2) {
                        ah2.z(parcel, i15);
                    } else {
                        locationSettingsStates = (LocationSettingsStates) ah2.f(parcel, i15, LocationSettingsStates.CREATOR);
                    }
                }
                ah2.m(parcel, iC14);
                return new LocationSettingsResult(status, locationSettingsStates);
            default:
                int iC15 = ah2.C(parcel);
                float fS7 = 0.0f;
                float fS8 = 0.0f;
                boolean zP10 = true;
                boolean zP11 = false;
                IBinder iBinderU2 = null;
                while (parcel.dataPosition() < iC15) {
                    int i16 = parcel.readInt();
                    char c12 = (char) i16;
                    if (c12 == 2) {
                        iBinderU2 = ah2.u(parcel, i16);
                    } else if (c12 == 3) {
                        zP11 = ah2.p(parcel, i16);
                    } else if (c12 == 4) {
                        fS7 = ah2.s(parcel, i16);
                    } else if (c12 == 5) {
                        zP10 = ah2.p(parcel, i16);
                    } else if (c12 != 6) {
                        ah2.z(parcel, i16);
                    } else {
                        fS8 = ah2.s(parcel, i16);
                    }
                }
                ah2.m(parcel, iC15);
                return new TileOverlayOptions(iBinderU2, zP11, fS7, zP10, fS8);
        }
    }

    @Override // android.os.Parcelable.Creator
    public final Object[] newArray(int i) {
        switch (this.a) {
            case 0:
                return new PolygonOptions[i];
            case 1:
                return new d3[i];
            case 2:
                return new b[i];
            case 3:
                return new be[i];
            case 4:
                return new DateValidatorPointBackward[i];
            case 5:
                return new yc0[i];
            case 6:
                return new a0[i];
            case 7:
                return new fs0[i];
            case 8:
                return new MediaDescriptionCompat[i];
            case 9:
                return new j11[i];
            case 10:
                return new d61[i];
            case 11:
                return new ParcelableVolumeInfo[i];
            case 12:
                return new ti1[i];
            case 13:
                return new vl1[i];
            case 14:
                return new ox1[i];
            case 15:
                return new g02[i];
            case 16:
                return new un[i];
            case 17:
                return new dj2[i];
            case 18:
                return new hj2[i];
            case 19:
                return new pk2[i];
            case 20:
                return new q01[i];
            case 21:
                return new fl2[i];
            case 22:
                return new CameraPosition[i];
            case 23:
                return new LocationAvailability[i];
            case 24:
                return new StrokeStyle[i];
            case 25:
                return new StyleSpan[i];
            case 26:
                return new sm1[i];
            case 27:
                return new Tile[i];
            case 28:
                return new LocationSettingsResult[i];
            default:
                return new TileOverlayOptions[i];
        }
    }
}
