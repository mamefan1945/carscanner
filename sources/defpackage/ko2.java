package defpackage;

import android.os.Bundle;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import com.google.android.play.core.tasks.zzi;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ko2 extends og3 implements IInterface {
    public final zzi a;
    public final /* synthetic */ kq2 b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ko2(kq2 kq2Var, zzi zziVar) {
        super("com.google.android.play.core.assetpacks.protocol.IAssetModuleServiceCallback");
        this.b = kq2Var;
        this.a = zziVar;
    }

    public void g1(Bundle bundle) {
        up2 up2Var = this.b.d;
        zzi zziVar = this.a;
        up2Var.c(zziVar);
        int i = bundle.getInt("error_code");
        kq2.g.b("onError(%d)", Integer.valueOf(i));
        zziVar.zzd(new rb(i));
    }

    public void h1(Bundle bundle, Bundle bundle2) {
        this.b.d.c(this.a);
        kq2.g.d("onGetChunkFileDescriptor", new Object[0]);
    }

    public void i1(List list) {
        this.b.d.c(this.a);
        kq2.g.d("onGetSessionStates", new Object[0]);
    }

    public void j1(Bundle bundle, Bundle bundle2) {
        this.b.e.c(this.a);
        kq2.g.d("onKeepAlive(%b)", Boolean.valueOf(bundle.getBoolean("keep_alive")));
    }

    @Override // defpackage.og3
    public final boolean zza(int i, Parcel parcel, Parcel parcel2, int i2) {
        up2 up2Var = this.b.d;
        zzi zziVar = this.a;
        switch (i) {
            case 2:
                int i3 = parcel.readInt();
                Parcelable.Creator creator = Bundle.CREATOR;
                up2Var.c(zziVar);
                kq2.g.d("onStartDownload(%d)", Integer.valueOf(i3));
                return true;
            case 3:
                int i4 = parcel.readInt();
                Parcelable.Creator creator2 = Bundle.CREATOR;
                up2Var.c(zziVar);
                kq2.g.d("onCancelDownload(%d)", Integer.valueOf(i4));
                return true;
            case 4:
                int i5 = parcel.readInt();
                Parcelable.Creator creator3 = Bundle.CREATOR;
                up2Var.c(zziVar);
                kq2.g.d("onGetSession(%d)", Integer.valueOf(i5));
                return true;
            case 5:
                i1(parcel.createTypedArrayList(Bundle.CREATOR));
                return true;
            case 6:
                Parcelable.Creator creator4 = Bundle.CREATOR;
                Bundle bundle = (Bundle) kh3.a(parcel);
                up2Var.c(zziVar);
                kq2.g.d("onNotifyChunkTransferred(%s, %s, %d, session=%d)", bundle.getString("module_name"), bundle.getString("slice_id"), Integer.valueOf(bundle.getInt("chunk_number")), Integer.valueOf(bundle.getInt("session_id")));
                return true;
            case 7:
                Parcelable.Creator creator5 = Bundle.CREATOR;
                g1((Bundle) kh3.a(parcel));
                return true;
            case 8:
                Parcelable.Creator creator6 = Bundle.CREATOR;
                Bundle bundle2 = (Bundle) kh3.a(parcel);
                up2Var.c(zziVar);
                kq2.g.d("onNotifyModuleCompleted(%s, sessionId=%d)", bundle2.getString("module_name"), Integer.valueOf(bundle2.getInt("session_id")));
                return true;
            case 9:
            default:
                return false;
            case 10:
                Parcelable.Creator creator7 = Bundle.CREATOR;
                Bundle bundle3 = (Bundle) kh3.a(parcel);
                up2Var.c(zziVar);
                kq2.g.d("onNotifySessionFailed(%d)", Integer.valueOf(bundle3.getInt("session_id")));
                return true;
            case 11:
                Parcelable.Creator creator8 = Bundle.CREATOR;
                j1((Bundle) kh3.a(parcel), (Bundle) kh3.a(parcel));
                return true;
            case 12:
                Parcelable.Creator creator9 = Bundle.CREATOR;
                h1((Bundle) kh3.a(parcel), (Bundle) kh3.a(parcel));
                return true;
            case 13:
                Parcelable.Creator creator10 = Bundle.CREATOR;
                up2Var.c(zziVar);
                kq2.g.d("onRequestDownloadInfo()", new Object[0]);
                return true;
            case 14:
                Parcelable.Creator creator11 = Bundle.CREATOR;
                up2Var.c(zziVar);
                kq2.g.d("onRemoveModule()", new Object[0]);
                return true;
            case 15:
                Parcelable.Creator creator12 = Bundle.CREATOR;
                up2Var.c(zziVar);
                kq2.g.d("onCancelDownloads()", new Object[0]);
                return true;
        }
    }
}
