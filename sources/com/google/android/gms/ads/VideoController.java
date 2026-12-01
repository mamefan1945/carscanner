package com.google.android.gms.ads;

import android.os.RemoteException;
import defpackage.li3;
import defpackage.r73;
import defpackage.rb3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class VideoController {
    public static final int PLAYBACK_STATE_ENDED = 3;
    public static final int PLAYBACK_STATE_PAUSED = 2;
    public static final int PLAYBACK_STATE_PLAYING = 1;
    public static final int PLAYBACK_STATE_READY = 5;
    public static final int PLAYBACK_STATE_UNKNOWN = 0;
    public final Object a = new Object();
    public r73 b;
    public VideoLifecycleCallbacks c;

    public final void a(r73 r73Var) {
        synchronized (this.a) {
            try {
                this.b = r73Var;
                VideoLifecycleCallbacks videoLifecycleCallbacks = this.c;
                if (videoLifecycleCallbacks != null) {
                    setVideoLifecycleCallbacks(videoLifecycleCallbacks);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public int getPlaybackState() {
        synchronized (this.a) {
            r73 r73Var = this.b;
            if (r73Var == null) {
                return 0;
            }
            try {
                return r73Var.r();
            } catch (RemoteException e) {
                li3.d("Unable to call getPlaybackState on video controller.", e);
                return 0;
            }
        }
    }

    public VideoLifecycleCallbacks getVideoLifecycleCallbacks() {
        VideoLifecycleCallbacks videoLifecycleCallbacks;
        synchronized (this.a) {
            videoLifecycleCallbacks = this.c;
        }
        return videoLifecycleCallbacks;
    }

    public boolean hasVideoContent() {
        boolean z;
        synchronized (this.a) {
            z = this.b != null;
        }
        return z;
    }

    public boolean isClickToExpandEnabled() {
        synchronized (this.a) {
            r73 r73Var = this.b;
            if (r73Var == null) {
                return false;
            }
            try {
                return r73Var.R();
            } catch (RemoteException e) {
                li3.d("Unable to call isClickToExpandEnabled.", e);
                return false;
            }
        }
    }

    public boolean isCustomControlsEnabled() {
        synchronized (this.a) {
            r73 r73Var = this.b;
            if (r73Var == null) {
                return false;
            }
            try {
                return r73Var.l();
            } catch (RemoteException e) {
                li3.d("Unable to call isUsingCustomPlayerControls.", e);
                return false;
            }
        }
    }

    public boolean isMuted() {
        synchronized (this.a) {
            r73 r73Var = this.b;
            if (r73Var == null) {
                return true;
            }
            try {
                return r73Var.x();
            } catch (RemoteException e) {
                li3.d("Unable to call isMuted on video controller.", e);
                return true;
            }
        }
    }

    public void mute(boolean z) {
        synchronized (this.a) {
            r73 r73Var = this.b;
            if (r73Var == null) {
                return;
            }
            try {
                r73Var.g(z);
            } catch (RemoteException e) {
                li3.d("Unable to call mute on video controller.", e);
            }
        }
    }

    public void pause() {
        synchronized (this.a) {
            r73 r73Var = this.b;
            if (r73Var == null) {
                return;
            }
            try {
                r73Var.f();
            } catch (RemoteException e) {
                li3.d("Unable to call pause on video controller.", e);
            }
        }
    }

    public void play() {
        synchronized (this.a) {
            r73 r73Var = this.b;
            if (r73Var == null) {
                return;
            }
            try {
                r73Var.h();
            } catch (RemoteException e) {
                li3.d("Unable to call play on video controller.", e);
            }
        }
    }

    public void setVideoLifecycleCallbacks(VideoLifecycleCallbacks videoLifecycleCallbacks) {
        rb3 rb3Var;
        synchronized (this.a) {
            this.c = videoLifecycleCallbacks;
            r73 r73Var = this.b;
            if (r73Var == null) {
                return;
            }
            if (videoLifecycleCallbacks == null) {
                rb3Var = null;
            } else {
                try {
                    rb3Var = new rb3(videoLifecycleCallbacks);
                } catch (RemoteException e) {
                    li3.d("Unable to call setVideoLifecycleCallbacks on video controller.", e);
                }
            }
            r73Var.s(rb3Var);
        }
    }

    public void stop() {
        synchronized (this.a) {
            r73 r73Var = this.b;
            if (r73Var == null) {
                return;
            }
            try {
                r73Var.N();
            } catch (RemoteException e) {
                li3.d("Unable to call stop on video controller.", e);
            }
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class VideoLifecycleCallbacks {
        public void onVideoEnd() {
        }

        public void onVideoPause() {
        }

        public void onVideoPlay() {
        }

        public void onVideoStart() {
        }

        public void onVideoMute(boolean z) {
        }
    }
}
