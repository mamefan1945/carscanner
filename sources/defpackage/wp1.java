package defpackage;

import com.bumptech.glide.util.pool.FactoryPools;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wp1 implements FactoryPools.Factory {
    @Override // com.bumptech.glide.util.pool.FactoryPools.Factory
    public final Object a() {
        try {
            return new xp1(MessageDigest.getInstance("SHA-256"));
        } catch (NoSuchAlgorithmException e) {
            my1.m(e);
            return null;
        }
    }
}
