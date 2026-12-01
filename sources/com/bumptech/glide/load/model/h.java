package com.bumptech.glide.load.model;

import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStream;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h implements FileLoader.FileOpener {
    @Override // com.bumptech.glide.load.model.FileLoader.FileOpener
    public final void a(Object obj) throws IOException {
        ((InputStream) obj).close();
    }

    @Override // com.bumptech.glide.load.model.FileLoader.FileOpener
    public final Object b(File file) {
        return new FileInputStream(file);
    }

    @Override // com.bumptech.glide.load.model.FileLoader.FileOpener
    public final Class getDataClass() {
        return InputStream.class;
    }
}
