package com.google.crypto.tink;

import com.google.errorprone.annotations.CheckReturnValue;
import com.google.errorprone.annotations.Immutable;
import defpackage.p5;
import javax.annotation.Nullable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Immutable
@CheckReturnValue
public final class SecretKeyAccess {
    public static final SecretKeyAccess a = new SecretKeyAccess();

    private SecretKeyAccess() {
    }

    public static SecretKeyAccess requireAccess(@Nullable SecretKeyAccess secretKeyAccess) {
        if (secretKeyAccess != null) {
            return secretKeyAccess;
        }
        p5.j("SecretKeyAccess is required");
        return null;
    }
}
