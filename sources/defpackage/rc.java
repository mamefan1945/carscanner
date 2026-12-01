package defpackage;

import android.media.MediaExtractor;
import android.media.MediaMetadataRetriever;
import android.os.IBinder;
import android.os.IInterface;
import android.os.ParcelFileDescriptor;
import android.util.Log;
import android.view.View;
import androidx.core.text.PrecomputedTextCompat;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.fragment.app.FragmentActivity;
import androidx.room.migration.AutoMigrationSpec;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.tracing.Trace;
import androidx.work.Tracer;
import com.bumptech.glide.manager.RequestManagerTreeNode;
import com.google.android.gms.ads.rewarded.RewardItem;
import com.google.android.gms.common.GoogleApiAvailability;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.common.api.internal.RemoteCall;
import com.google.android.gms.tasks.SuccessContinuation;
import com.google.android.gms.tasks.Task;
import com.google.android.gms.tasks.TaskCompletionSource;
import com.google.android.ump.FormError;
import com.google.android.ump.UserMessagingPlatform;
import com.google.crypto.tink.mac.ChunkedMacVerification;
import java.io.IOException;
import java.nio.ByteBuffer;
import java.util.Collections;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class rc implements AutoMigrationSpec, sd2, ji, ChunkedMacVerification, Tracer, ge0, RequestManagerTreeNode, ab2, SuccessContinuation, RewardItem, lj3, yl3, hu, UserMessagingPlatform.OnConsentFormLoadFailureListener, wk0, RemoteCall {
    public static final /* synthetic */ rc b = new rc(19);
    public static final /* synthetic */ rc c = new rc(29);
    public final /* synthetic */ byte a;

    public /* synthetic */ rc(byte b2) {
        this.a = b2;
    }

    @Override // defpackage.sd2
    public WindowInsetsCompat a(View view, WindowInsetsCompat windowInsetsCompat, td2 td2Var) {
        td2Var.bottom = windowInsetsCompat.getSystemWindowInsetBottom() + td2Var.bottom;
        boolean z = ViewCompat.getLayoutDirection(view) == 1;
        int systemWindowInsetLeft = windowInsetsCompat.getSystemWindowInsetLeft();
        int systemWindowInsetRight = windowInsetsCompat.getSystemWindowInsetRight();
        int i = td2Var.start + (z ? systemWindowInsetRight : systemWindowInsetLeft);
        td2Var.start = i;
        int i2 = td2Var.end;
        if (!z) {
            systemWindowInsetLeft = systemWindowInsetRight;
        }
        int i3 = i2 + systemWindowInsetLeft;
        td2Var.end = i3;
        ViewCompat.setPaddingRelative(view, i, td2Var.top, i3, td2Var.bottom);
        return windowInsetsCompat;
    }

    @Override // com.google.android.gms.common.api.internal.RemoteCall
    public void accept(Object obj, Object obj2) {
        Api.ClientKey clientKey = mu2.k;
        ((e73) obj).s(new mm2(false, null), (TaskCompletionSource) obj2);
    }

    @Override // androidx.work.Tracer
    public void b(String str) {
        Trace.beginSection(str);
    }

    @Override // defpackage.ji
    public byte[] c(int i, int i2, byte[] bArr) {
        byte[] bArr2 = new byte[i2];
        System.arraycopy(bArr, i, bArr2, 0, i2);
        return bArr2;
    }

    @Override // androidx.work.Tracer
    public void d() {
        Trace.endSection();
    }

    @Override // defpackage.ab2
    public void f(MediaExtractor mediaExtractor, Object obj) throws IOException {
        switch (this.a) {
            case 17:
                mediaExtractor.setDataSource(new za2((ByteBuffer) obj));
                break;
            default:
                mediaExtractor.setDataSource(((ParcelFileDescriptor) obj).getFileDescriptor());
                break;
        }
    }

    @Override // androidx.work.Tracer
    public void g(String str, int i) {
        str.getClass();
        Trace.endAsyncSection(str, i);
    }

    @Override // com.google.android.gms.ads.rewarded.RewardItem
    public int getAmount() {
        return 1;
    }

    @Override // com.google.android.gms.ads.rewarded.RewardItem
    public String getType() {
        return "";
    }

    @Override // androidx.room.migration.AutoMigrationSpec
    public void h(SupportSQLiteDatabase supportSQLiteDatabase) {
        supportSQLiteDatabase.getClass();
        supportSQLiteDatabase.h("UPDATE WorkSpec SET `last_enqueue_time` = -1 WHERE `last_enqueue_time` = 0");
    }

    @Override // defpackage.ab2
    public void i(MediaMetadataRetriever mediaMetadataRetriever, Object obj) {
        switch (this.a) {
            case 17:
                mediaMetadataRetriever.setDataSource(new za2((ByteBuffer) obj));
                break;
            default:
                mediaMetadataRetriever.setDataSource(((ParcelFileDescriptor) obj).getFileDescriptor());
                break;
        }
    }

    @Override // androidx.work.Tracer
    public boolean isEnabled() {
        return Trace.isEnabled();
    }

    @Override // androidx.work.Tracer
    public void j(String str, int i) {
        Trace.beginAsyncSection(str, i);
    }

    public float k(float f, float f2) {
        return 1.0f;
    }

    public boolean l(CharSequence charSequence) {
        return charSequence instanceof PrecomputedTextCompat;
    }

    @Override // com.bumptech.glide.manager.RequestManagerTreeNode
    public Set n() {
        return Collections.EMPTY_SET;
    }

    @Override // com.google.android.ump.UserMessagingPlatform.OnConsentFormLoadFailureListener
    public void onConsentFormLoadFailure(FormError formError) {
        Log.e("UserMessagingPlatform", "Failed to load and cache a form, error=".concat(String.valueOf(formError.getMessage())));
    }

    @Override // com.google.android.gms.tasks.SuccessContinuation
    public Task then(Object obj) {
        int i = GoogleApiAvailability.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        rm3 rm3Var = new rm3();
        rm3Var.a(null);
        return rm3Var;
    }

    @Override // defpackage.lj3
    public Object zza(IBinder iBinder) {
        IBinder iBinder2 = iBinder;
        switch (this.a) {
            case 21:
                if (iBinder2 == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IOutOfContextTesterCreator");
                return iInterfaceQueryLocalInterface instanceof l63 ? (l63) iInterfaceQueryLocalInterface : new l63(iBinder2, "com.google.android.gms.ads.internal.client.IOutOfContextTesterCreator", (byte) 5);
            case 22:
            default:
                int i = u03.a;
                if (iBinder2 == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface2 = iBinder2.queryLocalInterface("com.google.android.gms.ads.measurement.IMeasurementManager");
                return iInterfaceQueryLocalInterface2 instanceof v03 ? (v03) iInterfaceQueryLocalInterface2 : new t03(iBinder2, "com.google.android.gms.ads.measurement.IMeasurementManager", (byte) 5);
            case 23:
                if (iBinder2 == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface3 = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdLoaderBuilderCreator");
                return iInterfaceQueryLocalInterface3 instanceof yx2 ? (yx2) iInterfaceQueryLocalInterface3 : new yx2(iBinder2);
            case 24:
                if (iBinder2 == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface4 = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IMobileAdsSettingManagerCreator");
                return iInterfaceQueryLocalInterface4 instanceof v33 ? (v33) iInterfaceQueryLocalInterface4 : new v33(iBinder2);
        }
    }

    @Override // defpackage.yl3
    public Object zzb() {
        return new km2();
    }

    @Override // defpackage.ge0
    public void e(FragmentActivity fragmentActivity) {
    }
}
