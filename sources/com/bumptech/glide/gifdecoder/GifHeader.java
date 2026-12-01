package com.bumptech.glide.gifdecoder;

import defpackage.eg0;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GifHeader {
    public static final int NETSCAPE_LOOP_COUNT_DOES_NOT_EXIST = -1;
    public static final int NETSCAPE_LOOP_COUNT_FOREVER = 0;
    public eg0 d;
    public int f;
    public int g;
    public boolean h;
    public int i;
    public int j;
    public int k;
    public int[] a = null;
    public byte b = 0;
    public int c = 0;
    public final ArrayList e = new ArrayList();
    public int l = -1;

    public int getHeight() {
        return this.g;
    }

    public int getNumFrames() {
        return this.c;
    }

    public int getStatus() {
        return this.b;
    }

    public int getWidth() {
        return this.f;
    }
}
