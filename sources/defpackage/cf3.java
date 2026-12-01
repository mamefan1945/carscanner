package defpackage;

import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import android.util.Log;
import java.io.UnsupportedEncodingException;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class cf3 extends jj2 implements IInterface {
    public final int b;

    public cf3(byte[] bArr) {
        super("com.google.android.gms.common.internal.ICertData", (byte) 2);
        if (bArr.length == 25) {
            this.b = Arrays.hashCode(bArr);
        } else {
            p5.g();
            throw null;
        }
    }

    public static byte[] l1(String str) {
        try {
            return str.getBytes("ISO-8859-1");
        } catch (UnsupportedEncodingException e) {
            gi0.a(e);
            return null;
        }
    }

    public final boolean equals(Object obj) {
        if (obj instanceof cf3) {
            try {
                cf3 cf3Var = (cf3) obj;
                if (cf3Var.b == this.b) {
                    return Arrays.equals(k1(), (byte[]) m81.l1(new m81(cf3Var.k1())));
                }
            } catch (RemoteException e) {
                Log.e("GoogleCertificates", "Failed to get Google certificates from remote", e);
                return false;
            }
        }
        return false;
    }

    @Override // defpackage.jj2
    public final boolean h1(int i, Parcel parcel, Parcel parcel2) {
        if (i == 1) {
            m81 m81Var = new m81(k1());
            parcel2.writeNoException();
            yz2.b(parcel2, m81Var);
            return true;
        }
        if (i != 2) {
            return false;
        }
        parcel2.writeNoException();
        parcel2.writeInt(this.b);
        return true;
    }

    public final int hashCode() {
        return this.b;
    }

    public abstract byte[] k1();
}
