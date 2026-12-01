package com.bumptech.glide.load.model;

import android.util.Base64;
import defpackage.jj1;
import java.io.ByteArrayInputStream;
import java.io.IOException;
import java.io.InputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e implements DataUrlLoader.DataDecoder {
    @Override // com.bumptech.glide.load.model.DataUrlLoader.DataDecoder
    public final void a(Object obj) throws IOException {
        ((InputStream) obj).close();
    }

    @Override // com.bumptech.glide.load.model.DataUrlLoader.DataDecoder
    public final ByteArrayInputStream b(String str) {
        if (!str.startsWith("data:image")) {
            jj1.h("Not a valid image data URL.");
            return null;
        }
        int iIndexOf = str.indexOf(44);
        if (iIndexOf == -1) {
            jj1.h("Missing comma in data URL.");
            return null;
        }
        if (str.substring(0, iIndexOf).endsWith(";base64")) {
            return new ByteArrayInputStream(Base64.decode(str.substring(iIndexOf + 1), 0));
        }
        jj1.h("Not a base64 image data URL.");
        return null;
    }
}
