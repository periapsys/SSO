<template>
	<div class="col-12 col-md-12 col-lg-12 auth-main-col text-center p-5">
		<div class="d-flex flex-column align-content-end">
			<div class="app-auth-body mx-auto">
				<div class="app-auth-branding mb-4"><a class="app-logo" href="index.html"><img class="logo-icon"
							:src="require('@/assets/logo.png')" alt="logo"></a></div>
				<h2 class="auth-heading text-center mb-3">Reset Password</h2>
				<div class="auth-form-container text-start">
					<form class="auth-form login-form" @submit.prevent="submit()">
						<div class="mb-3">
							<label for="new-password">New password</label>
							<div class="input-group">
								 <label for="new-password" class="visually-hidden">-</label>
								<input type="password" id="new-password" class="form-control signin-password"
									placeholder="New password" required="required" v-model="param.newPassword"
									autocomplete="off" ref="NewPassword">
								<button class="btn app-btn-outline-secondary" type="button" tabindex="-1"
									@click="toggleViewKey('new-password')">
									<i class="bi bi-eye"></i>
								</button>
								<div class="invalid-feedback">
									{{ errorMessage }}
								</div>
							</div>

						</div><!--//form-group-->
						<div class="mb-3">
							<label for="re-new-password">Repeat password</label>
							<div class="input-group">
								<label for="re-new-password" class="visually-hidden">-</label>
								<input type="password" id="re-new-password" class="form-control signin-password"
									placeholder="New password" required="required" v-model="param.repeatPassword"
									autocomplete="off" ref="RepeatPassword">
								<button class="btn app-btn-outline-secondary" type="button" tabindex="-1"
									@click="toggleViewKey('re-new-password')">
									<i class="bi bi-eye"></i>
								</button>
								<div class="invalid-feedback">
									{{ errorMessage }}
								</div>
							</div>

						</div><!--//form-group-->
						<!-- CAPTCHA -->
						<div class="mb-3 text-center">
							<img :src="captchaImage" alt="captcha" class="border rounded p-2 bg-light"
								style="height:60px;" />
						</div>

						<div class="input-group mb-4">
							<label for="captchaAnswer" class="visually-hidden">-</label>
							<input id="captchaAnswer" type="text" class="form-control" placeholder="Enter captcha" required="required"
								v-model="captchaAnswer" autocomplete="off">

							<button class="btn btn-outline-secondary" type="button" @click="getCaptcha(this.captchaId)">

								<i class="bi bi-arrow-clockwise"></i>
							</button>
						</div>
						<div class="text-center">
							<button type="submit" class="btn app-btn-primary w-100 theme-btn mx-auto">Submit</button>
							<div class="auth-option text-center pt-5"><a class="text-link" href="#"
									@click="back">Back</a>
							</div>
						</div>
					</form>
				</div><!--//auth-form-container-->

			</div><!--//auth-body-->
		</div><!--//flex-column-->
	</div><!--//auth-main-col-->
</template>

<script>
import { loadCaptcha } from '@/services/captcha.service';
import { resetPasswordInit, resetPassword } from "@/services/authentication.service";
import { emitter } from '@/services/emitter.service';
import { getVisitorId } from "@/services/fingerprint.service"
export default {
	data: () => ({
		param: new Object(),
		errorMessage: '---',
		captchaImage: '',
		captchaId: '',
		captchaAnswer: ''
	}),
	async mounted() {
		const visitorId = await getVisitorId();
		const query = this.$route.query;

		this.param.userId = query.userId;
		this.param.token = query.token;

		resetPasswordInit(query.token).then(r => {
			this.getCaptcha(visitorId);
		}, err => {
			this.$router.push("/404");
		});
	},
	methods: {
		submit() {
			emitter.emit('showLoader', true);

			this.param.captcha = {
				id: this.captchaId,
				answer: this.captchaAnswer
			};

			// Clear error messages
			const allInputs = document.querySelectorAll('.is-invalid');

			allInputs.forEach((input) => {
				input.classList.remove('is-invalid');
			});

			resetPassword(this.param).then(r => {
				emitter.emit('showLoader', false);
				alert('Change password successful.');
				this.$router.push("/");
			}, error => {
				emitter.emit('showLoader', false);

				// Check if the error is related to a specific input field
				if (error && error.response && error.response.data && error.response.data.errors) {
					const errorField = Object.keys(error.response.data.errors)[0];

					// Add 'is-invalid' class to the corresponding input field
					const inputElement = this.$refs[errorField];
					if (inputElement) {
						inputElement.classList.add('is-invalid');

						const errorMessage = Object.values(error.response.data.errors)[0][0];
						this.errorMessage = errorMessage;
					}
				}
				else {
					alert('Change password failed.');
				}

				return false;
			});
		},
		back() {
			history.back();
		},
		toggleViewKey(param) {
			var e = document.getElementById(param);
			if (e.type === "password") {
				e.type = "text";
			} else {
				e.type = "password";
			}
		},
		getCaptcha(id) {
			loadCaptcha(id).then(r => {
				this.captchaImage = r.data.image;
				this.captchaId = r.data.id;
				this.captchaAnswer = '';
			});
		}
	}
}
</script>