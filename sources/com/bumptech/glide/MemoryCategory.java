package com.bumptech.glide;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public enum MemoryCategory {
    LOW(0.5f),
    NORMAL(1.0f),
    HIGH(1.5f);

    public final float a;

    MemoryCategory(float f) {
        this.a = f;
    }

    public float getMultiplier() {
        return this.a;
    }
}
