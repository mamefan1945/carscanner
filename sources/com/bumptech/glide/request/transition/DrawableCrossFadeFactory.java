package com.bumptech.glide.request.transition;

import android.graphics.drawable.Drawable;
import com.bumptech.glide.load.DataSource;
import defpackage.dx0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class DrawableCrossFadeFactory implements TransitionFactory<Drawable> {
    public final int a;
    public final boolean b;
    public DrawableCrossFadeTransition c;

    public DrawableCrossFadeFactory(int i, boolean z) {
        this.a = i;
        this.b = z;
    }

    @Override // com.bumptech.glide.request.transition.TransitionFactory
    public Transition<Drawable> build(DataSource dataSource, boolean z) {
        if (dataSource == DataSource.MEMORY_CACHE) {
            return NoTransition.get();
        }
        DrawableCrossFadeTransition drawableCrossFadeTransition = this.c;
        if (drawableCrossFadeTransition != null) {
            return drawableCrossFadeTransition;
        }
        DrawableCrossFadeTransition drawableCrossFadeTransition2 = new DrawableCrossFadeTransition(this.a, this.b);
        this.c = drawableCrossFadeTransition2;
        return drawableCrossFadeTransition2;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public final int a;
        public boolean b;

        public Builder() {
            this(dx0.DEFAULT_FADE_ANIM_DURATION);
        }

        public DrawableCrossFadeFactory build() {
            return new DrawableCrossFadeFactory(this.a, this.b);
        }

        public Builder setCrossFadeEnabled(boolean z) {
            this.b = z;
            return this;
        }

        public Builder(int i) {
            this.a = i;
        }
    }
}
