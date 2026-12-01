package defpackage;

import java.math.BigInteger;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Random;
import java.util.UUID;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class is2 {
    public static final is2 e = new is2();
    public static final /* synthetic */ int zza = 0;
    public final ea3 a;
    public final xq2 b;
    public final sa2 c;
    public final Random d;

    public is2() {
        ea3 ea3Var = new ea3();
        xq2 xq2Var = new xq2(new du2("com.google.android.gms.ads.AdManagerCreatorImpl", (byte) 4), new du2("com.google.android.gms.ads.AdLoaderBuilderCreatorImpl", (byte) 3), new du2("com.google.android.gms.ads.MobileAdsSettingManagerCreatorImpl", (byte) 2), new du2("com.google.android.gms.ads.NativeAdViewDelegateCreatorImpl", (byte) 0), new du2("com.google.android.gms.ads.AdOverlayCreatorImpl", (byte) 1), new du2("com.google.android.gms.ads.AdPreloaderRemoteCreatorImpl", (byte) 5));
        UUID uuidRandomUUID = UUID.randomUUID();
        byte[] byteArray = BigInteger.valueOf(uuidRandomUUID.getLeastSignificantBits()).toByteArray();
        byte[] byteArray2 = BigInteger.valueOf(uuidRandomUUID.getMostSignificantBits()).toByteArray();
        new BigInteger(1, byteArray).toString();
        for (int i = 0; i < 2; i++) {
            try {
                MessageDigest messageDigest = MessageDigest.getInstance("MD5");
                messageDigest.update(byteArray);
                messageDigest.update(byteArray2);
                byte[] bArr = new byte[8];
                System.arraycopy(messageDigest.digest(), 0, bArr, 0, 8);
                new BigInteger(1, bArr).toString();
            } catch (NoSuchAlgorithmException unused) {
            }
        }
        sa2 sa2Var = new sa2(0, 250505300);
        Random random = new Random();
        this.a = ea3Var;
        this.b = xq2Var;
        this.c = sa2Var;
        this.d = random;
    }
}
