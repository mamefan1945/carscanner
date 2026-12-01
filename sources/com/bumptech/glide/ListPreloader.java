package com.bumptech.glide;

import android.widget.AbsListView;
import defpackage.ct0;
import defpackage.gv0;
import java.util.List;
import java.util.Queue;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ListPreloader<T> implements AbsListView.OnScrollListener {
    public final int a;
    public final gv0 b;
    public final RequestManager c;
    public final PreloadModelProvider d;
    public final PreloadSizeProvider e;
    public int f;
    public int g;
    public int i;
    public int h = -1;
    public boolean j = true;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface PreloadModelProvider<U> {
        RequestBuilder a();

        List b();
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface PreloadSizeProvider<T> {
        int[] getPreloadSize(Object obj, int i, int i2);
    }

    public ListPreloader(RequestManager requestManager, PreloadModelProvider<T> preloadModelProvider, PreloadSizeProvider<T> preloadSizeProvider, int i) {
        this.c = requestManager;
        this.d = preloadModelProvider;
        this.e = preloadSizeProvider;
        this.a = i;
        this.b = new gv0(i + 1);
    }

    public final void a(int i, boolean z) {
        int iMin;
        int iMax;
        if (this.j != z) {
            this.j = z;
            int i2 = 0;
            while (true) {
                gv0 gv0Var = this.b;
                if (i2 >= ((Queue) gv0Var.b).size()) {
                    break;
                }
                Queue queue = (Queue) gv0Var.b;
                ct0 ct0Var = (ct0) queue.poll();
                queue.offer(ct0Var);
                ct0Var.b = 0;
                ct0Var.a = 0;
                this.c.clear(ct0Var);
                i2++;
            }
        }
        int i3 = this.a;
        if (!z) {
            i3 = -i3;
        }
        int i4 = i3 + i;
        if (i < i4) {
            iMax = Math.max(this.f, i);
            iMin = i4;
        } else {
            iMin = Math.min(this.g, i);
            iMax = i4;
        }
        int iMin2 = Math.min(this.i, iMin);
        int iMin3 = Math.min(this.i, Math.max(0, iMax));
        PreloadModelProvider preloadModelProvider = this.d;
        if (i < i4) {
            for (int i5 = iMin3; i5 < iMin2; i5++) {
                b(preloadModelProvider.b(), i5, true);
            }
        } else {
            for (int i6 = iMin2 - 1; i6 >= iMin3; i6--) {
                b(preloadModelProvider.b(), i6, false);
            }
        }
        this.g = iMin3;
        this.f = iMin2;
    }

    public final void b(List list, int i, boolean z) {
        int size = list.size();
        if (z) {
            for (int i2 = 0; i2 < size; i2++) {
                c(i, i2, list.get(i2));
            }
            return;
        }
        for (int i3 = size - 1; i3 >= 0; i3--) {
            c(i, i3, list.get(i3));
        }
    }

    public final void c(int i, int i2, Object obj) {
        int[] preloadSize;
        RequestBuilder requestBuilderA;
        if (obj == null || (preloadSize = this.e.getPreloadSize(obj, i, i2)) == null || (requestBuilderA = this.d.a()) == null) {
            return;
        }
        int i3 = preloadSize[0];
        int i4 = preloadSize[1];
        Queue queue = (Queue) this.b.b;
        ct0 ct0Var = (ct0) queue.poll();
        queue.offer(ct0Var);
        ct0Var.b = i3;
        ct0Var.a = i4;
        requestBuilderA.into(ct0Var);
    }

    @Override // android.widget.AbsListView.OnScrollListener
    public void onScroll(AbsListView absListView, int i, int i2, int i3) {
        if (this.i == 0 && i3 == 0) {
            return;
        }
        this.i = i3;
        int i4 = this.h;
        if (i > i4) {
            a(i2 + i, true);
        } else if (i < i4) {
            a(i, false);
        }
        this.h = i;
    }

    @Override // android.widget.AbsListView.OnScrollListener
    public void onScrollStateChanged(AbsListView absListView, int i) {
    }
}
