package defpackage;

import android.content.ContentValues;
import android.content.res.AssetFileDescriptor;
import android.media.MediaExtractor;
import android.media.MediaMetadataRetriever;
import android.os.IBinder;
import android.os.IInterface;
import androidx.room.migration.AutoMigrationSpec;
import androidx.sqlite.db.SupportSQLiteDatabase;
import androidx.window.area.WindowAreaSession;
import androidx.window.extensions.area.WindowAreaComponent;
import com.bumptech.glide.manager.RequestManagerTreeNode;
import com.google.android.gms.common.GoogleApiAvailability;
import com.google.android.gms.common.api.Api;
import com.google.android.gms.tasks.Continuation;
import com.google.android.gms.tasks.SuccessContinuation;
import com.google.android.gms.tasks.Task;
import com.google.crypto.tink.aead.internal.InsecureNonceChaCha20Poly1305;
import com.google.crypto.tink.aead.internal.InsecureNonceChaCha20Poly1305Jce;
import com.google.crypto.tink.hybrid.internal.HpkeAead;
import com.google.crypto.tink.hybrid.internal.HpkeUtil;
import com.google.crypto.tink.mac.ChunkedMacVerification;
import com.google.gson.JsonDeserializationContext;
import com.google.gson.JsonSerializationContext;
import java.io.IOException;
import java.security.InvalidAlgorithmParameterException;
import java.util.Arrays;
import java.util.Collections;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qc implements AutoMigrationSpec, ji, HpkeAead, ChunkedMacVerification, ts, RequestManagerTreeNode, ej0, WindowAreaSession, jr1, JsonSerializationContext, JsonDeserializationContext, ab2, SuccessContinuation, gu, lj3, Continuation, nv1 {
    public static final /* synthetic */ qc b = new qc((byte) 19);
    public static final /* synthetic */ qc c = new qc((byte) 27);
    public static final /* synthetic */ qc d = new qc((byte) 28);
    public final /* synthetic */ byte a;

    public qc(WindowAreaComponent windowAreaComponent) {
        this.a = (byte) 12;
        windowAreaComponent.getClass();
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public byte[] a(byte[] bArr, byte[] bArr2, byte[] bArr3, int i, byte[] bArr4) throws InvalidAlgorithmParameterException {
        if (bArr.length != 32) {
            throw new InvalidAlgorithmParameterException("Unexpected key length: 32");
        }
        if (InsecureNonceChaCha20Poly1305Jce.isSupported()) {
            return InsecureNonceChaCha20Poly1305Jce.create(bArr).decrypt(bArr2, bArr3, i, bArr4);
        }
        return new InsecureNonceChaCha20Poly1305(bArr).decrypt(bArr2, Arrays.copyOfRange(bArr3, i, bArr3.length), bArr4);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public byte[] b(byte[] bArr, byte[] bArr2, byte[] bArr3, int i, byte[] bArr4) throws InvalidAlgorithmParameterException {
        if (bArr.length != 32) {
            throw new InvalidAlgorithmParameterException("Unexpected key length: 32");
        }
        if (InsecureNonceChaCha20Poly1305Jce.isSupported()) {
            return InsecureNonceChaCha20Poly1305Jce.create(bArr).encrypt(bArr2, bArr3, i, bArr4);
        }
        byte[] bArrEncrypt = new InsecureNonceChaCha20Poly1305(bArr).encrypt(bArr2, bArr3, bArr4);
        if (bArrEncrypt.length > Integer.MAX_VALUE - i) {
            throw new InvalidAlgorithmParameterException("Plaintext too long");
        }
        byte[] bArr5 = new byte[bArrEncrypt.length + i];
        System.arraycopy(bArrEncrypt, 0, bArr5, i, bArrEncrypt.length);
        return bArr5;
    }

    @Override // defpackage.ji
    public byte[] c(int i, int i2, byte[] bArr) {
        return Arrays.copyOfRange(bArr, i, i2 + i);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public byte[] d(byte[] bArr, byte[] bArr2, byte[] bArr3, byte[] bArr4) {
        return b(bArr, bArr2, bArr3, 0, bArr4);
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public int e() {
        return 32;
    }

    @Override // defpackage.ab2
    public void f(MediaExtractor mediaExtractor, Object obj) throws IOException {
        AssetFileDescriptor assetFileDescriptor = (AssetFileDescriptor) obj;
        mediaExtractor.setDataSource(assetFileDescriptor.getFileDescriptor(), assetFileDescriptor.getStartOffset(), assetFileDescriptor.getLength());
    }

    @Override // com.google.crypto.tink.hybrid.internal.HpkeAead
    public byte[] g() {
        return HpkeUtil.CHACHA20_POLY1305_AEAD_ID;
    }

    @Override // androidx.room.migration.AutoMigrationSpec
    public void h(SupportSQLiteDatabase supportSQLiteDatabase) {
        supportSQLiteDatabase.getClass();
        supportSQLiteDatabase.h("UPDATE workspec SET period_count = 1 WHERE last_enqueue_time <> 0 AND interval_duration <> 0");
        ContentValues contentValues = new ContentValues(1);
        contentValues.put("last_enqueue_time", Long.valueOf(System.currentTimeMillis()));
        supportSQLiteDatabase.D(contentValues, new Object[0]);
    }

    @Override // defpackage.ab2
    public void i(MediaMetadataRetriever mediaMetadataRetriever, Object obj) {
        AssetFileDescriptor assetFileDescriptor = (AssetFileDescriptor) obj;
        mediaMetadataRetriever.setDataSource(assetFileDescriptor.getFileDescriptor(), assetFileDescriptor.getStartOffset(), assetFileDescriptor.getLength());
    }

    @Override // com.bumptech.glide.manager.RequestManagerTreeNode
    public Set n() {
        return Collections.EMPTY_SET;
    }

    @Override // com.google.android.gms.tasks.Continuation
    public /* synthetic */ Object then(Task task) {
        switch (this.a) {
            case 27:
                Api.ClientKey clientKey = mu2.k;
                break;
            default:
                Api.ClientKey clientKey2 = mu2.k;
                break;
        }
        return null;
    }

    @Override // defpackage.lj3
    public Object zza(IBinder iBinder) {
        IBinder iBinder2 = iBinder;
        switch (this.a) {
            case 21:
                int i = nx2.a;
                if (iBinder2 == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.overlay.client.IAdOverlayCreator");
                return iInterfaceQueryLocalInterface instanceof ox2 ? (ox2) iInterfaceQueryLocalInterface : new mx2(iBinder2);
            case 22:
                int i2 = hz2.a;
                if (iBinder2 == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface2 = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.signals.ISignalGeneratorCreator");
                return iInterfaceQueryLocalInterface2 instanceof iz2 ? (iz2) iInterfaceQueryLocalInterface2 : new gz2(iBinder2, "com.google.android.gms.ads.internal.signals.ISignalGeneratorCreator", (byte) 5);
            case 23:
                int i3 = fx2.a;
                if (iBinder2 == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface3 = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.offline.IOfflineUtilsCreator");
                return iInterfaceQueryLocalInterface3 instanceof gx2 ? (gx2) iInterfaceQueryLocalInterface3 : new ex2(iBinder2, "com.google.android.gms.ads.internal.offline.IOfflineUtilsCreator", (byte) 5);
            case 24:
                if (iBinder2 == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface4 = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdPreloaderCreator");
                return iInterfaceQueryLocalInterface4 instanceof i13 ? (i13) iInterfaceQueryLocalInterface4 : new i13(iBinder2);
            default:
                int i4 = tt2.a;
                if (iBinder2 == null) {
                    return null;
                }
                IInterface iInterfaceQueryLocalInterface5 = iBinder2.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdViewDelegateCreator");
                return iInterfaceQueryLocalInterface5 instanceof ut2 ? (ut2) iInterfaceQueryLocalInterface5 : new st2(iBinder2);
        }
    }

    public /* synthetic */ qc(byte b2) {
        this.a = b2;
    }

    @Override // com.google.android.gms.tasks.SuccessContinuation
    public Task then(Object obj) {
        int i = GoogleApiAvailability.GOOGLE_PLAY_SERVICES_VERSION_CODE;
        rm3 rm3Var = new rm3();
        rm3Var.a(null);
        return rm3Var;
    }

    @Override // defpackage.jr1
    public void onScrollLimit(int i, int i2, int i3, boolean z) {
    }

    @Override // defpackage.jr1
    public void onScrollProgress(int i, int i2, int i3, int i4) {
    }
}
